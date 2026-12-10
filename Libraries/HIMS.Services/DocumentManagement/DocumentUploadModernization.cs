using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;
using HIMS.Core.Infrastructure;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Text.Json;

namespace HIMS.Services.DocumentManagement
{
    public partial class DocumentUploadService
    {
        private IQueryable<DocumentFile> DocumentProjection(bool metadata)
        {
            var source = from d in _context.DocumentFiles.AsNoTracking()
                         join c in _context.DocumentCategories on d.DocCatId equals c.Id
                         where !d.IsDeleted
                         select new { d, c };
            if (!metadata)
                return source.Select(x => new DocumentFile
                {
                    Id = x.d.Id, AdmissionId = x.d.AdmissionId, DocCatId = x.d.DocCatId,
                    CategoryName = x.c.DocCategory, OrgFileName = x.d.OrgFileName,
                    SavedFileName = x.d.SavedFileName, FileTags = x.d.FileTags,
                    CreatedDate = x.d.CreatedDate, CreatedBy = x.d.CreatedBy, IsActive = x.d.IsActive,
                    DocNo = x.d.DocNo, FileKind = x.d.FileKind, FileSize = x.d.FileSize
                });
            return source.Select(x => new DocumentFile
            {
                Id = x.d.Id, AdmissionId = x.d.AdmissionId, DocCatId = x.d.DocCatId,
                CategoryName = x.c.DocCategory, OrgFileName = x.d.OrgFileName,
                SavedFileName = x.d.SavedFileName, FileTags = x.d.FileTags,
                CreatedDate = x.d.CreatedDate, CreatedBy = x.d.CreatedBy, IsActive = x.d.IsActive,
                DocNo = x.d.DocNo, FileKind = x.d.FileKind, FileSize = x.d.FileSize,
                PatientId = x.d.PatientId, RegistrationNo = x.d.RegistrationNo, VisitNo = x.d.VisitNo,
                OriginalFileName = x.d.OriginalFileName, PhysicalStoragePath = x.d.PhysicalStoragePath,
                DocumentType = x.d.DocumentType, UploadedBy = x.d.UploadedBy,
                UploadDateTime = x.d.UploadDateTime, FileExtension = x.d.FileExtension,
                ScanUploadSource = x.d.ScanUploadSource
            });
        }

        public async Task<DocumentFile?> GetById(long id) =>
            await DocumentProjection(await HasDocumentMetadataColumnsAsync()).FirstOrDefaultAsync(d => d.Id == id);

        public async Task<(List<DocumentFile> Items, int TotalCount)> SearchDocuments(long admissionId, long categoryId, string keyword, string kind, int page, int pageSize)
        {
            var query = DocumentProjection(await HasDocumentMetadataColumnsAsync());
            if (admissionId > 0) query = query.Where(d => d.AdmissionId == admissionId);
            if (categoryId > 0) query = query.Where(d => d.DocCatId == categoryId);
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                keyword = keyword.Trim();
                query = query.Where(d => d.OrgFileName.Contains(keyword) ||
                    (d.FileTags != null && d.FileTags.Contains(keyword)) ||
                    (d.DocNo != null && d.DocNo.Contains(keyword)));
            }
            if (!string.IsNullOrWhiteSpace(kind) && !kind.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                kind = kind.Trim();
                query = query.Where(d => d.FileKind == kind);
            }
            var count = await query.CountAsync();
            var items = await query.OrderByDescending(d => d.CreatedDate).ThenByDescending(d => d.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, count);
        }

        public async Task<List<DocumentFolderStatistic>> GetFolderStatistics(long admissionId) =>
            await _context.DocumentFiles.AsNoTracking().Where(d => !d.IsDeleted && (admissionId == 0 || d.AdmissionId == admissionId))
                .GroupBy(d => d.DocCatId).Select(g => new DocumentFolderStatistic { CategoryId = g.Key, DocumentCount = g.Count() }).ToListAsync();

        public async Task<bool> Rename(long id, string name, int userId, string userName)
        {
            var document = await GetById(id);
            if (document == null) return false;
            var oldName = document.OrgFileName;
            await HydrateAuditScopeAsync(document);
            _context.DocumentFiles.Attach(document);
            document.OrgFileName = name;
            _context.Entry(document).Property(d => d.OrgFileName).IsModified = true;
            if (await HasDocumentMetadataColumnsAsync())
            {
                document.OriginalFileName = name;
                _context.Entry(document).Property(d => d.OriginalFileName).IsModified = true;
            }
            _context.DocumentAuditLogs.Add(CreateAudit(document, "Renamed", userId, userName,
                new { OldName = oldName, NewName = name }));
            return await _context.SaveChangesAsync(userId, userName) > 0;
        }

        public async Task<bool> Move(long id, long categoryId, long admissionId, long patientId, int userId, string userName)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            if (await DocumentCategoryLock.LockAsync(_context, categoryId) != true)
                throw new ArgumentException("Destination category is invalid.");
            var document = await GetById(id);
            if (document == null || document.AdmissionId != admissionId) return false;
            await HydrateAuditScopeAsync(document);
            if (document.PatientId != patientId) return false;
            var oldCategoryId = document.DocCatId;
            var fromCategory = await GetCategoryPathAsync(oldCategoryId);
            var toCategory = await GetCategoryPathAsync(categoryId);
            _context.DocumentFiles.Attach(document);
            document.DocCatId = categoryId;
            _context.Entry(document).Property(d => d.DocCatId).IsModified = true;
            _context.DocumentAuditLogs.Add(CreateAudit(document, "Moved", userId, userName,
                new { FromCategoryId = oldCategoryId, FromCategory = fromCategory, ToCategoryId = categoryId, ToCategory = toCategory }));
            var affected = await _context.SaveChangesAsync(userId, userName);
            await transaction.CommitAsync();
            return affected > 0;
        }

        internal async Task<string?> GetCategoryPathAsync(long? categoryId)
        {
            var parts = new List<string>();
            var visited = new HashSet<long>();
            while (categoryId is > 0 && visited.Add(categoryId.Value))
            {
                var current = await _context.DocumentCategories.AsNoTracking()
                    .Where(c => c.Id == categoryId.Value)
                    .Select(c => new { c.DocCategory, c.ParentId })
                    .FirstOrDefaultAsync();
                if (current == null) break;
                parts.Insert(0, current.DocCategory);
                categoryId = current.ParentId;
            }
            return parts.Count == 0 ? null : string.Join(" / ", parts);
        }

        public async Task<bool> Delete(long id, int userId, string userName)
        {
            var document = await GetById(id);
            if (document == null) return false;
            await HydrateAuditScopeAsync(document);
            _context.DocumentFiles.Attach(document);
            document.IsDeleted = true;
            _context.DocumentAuditLogs.Add(CreateAudit(document, "Deleted", userId, userName,
                new { StoredFileName = document.SavedFileName }));
            return await _context.SaveChangesAsync(userId, userName, true) > 0;
        }

        public async Task<(List<DocumentAuditLog> Items, int TotalCount)> GetAuditLogs(
            long patientId, long admissionId, int page, int pageSize)
        {
            var query = _context.DocumentAuditLogs.AsNoTracking()
                .Where(item => item.AdmissionId == admissionId &&
                    (patientId <= 0 || item.PatientId == patientId));
            var total = await query.CountAsync();
            var items = await query.OrderByDescending(item => item.ActionDate)
                .ThenByDescending(item => item.Id)
                .Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            return (items, total);
        }

        private static DocumentAuditLog CreateAudit(
            DocumentFile document, string action, int userId, string userName, object details) =>
            new()
            {
                DocumentId = document.Id,
                AdmissionId = document.AdmissionId,
                PatientId = document.PatientId,
                RegistrationNo = document.RegistrationNo,
                VisitNo = document.VisitNo,
                Action = action,
                FileName = document.OrgFileName,
                Details = JsonSerializer.Serialize(details),
                ActionById = userId,
                ActionByName = userName,
                ActionDate = AppTime.Now
            };

        private async Task HydrateAuditScopeAsync(DocumentFile document)
        {
            if (document.PatientId.HasValue && !string.IsNullOrWhiteSpace(document.RegistrationNo) &&
                !string.IsNullOrWhiteSpace(document.VisitNo))
                return;
            var admission = await _context.Admissions.AsNoTracking()
                .Where(item => item.AdmissionId == document.AdmissionId)
                .Select(item => new { item.RegId, item.Ipdno, item.Ipnumber })
                .FirstOrDefaultAsync();
            if (admission?.RegId == null) return;
            document.PatientId = admission.RegId;
            document.VisitNo = admission.Ipdno ??
                admission.Ipnumber?.ToString(System.Globalization.CultureInfo.InvariantCulture);
            document.RegistrationNo = await _context.Registrations.AsNoTracking()
                .Where(item => item.RegId == admission.RegId.Value)
                .Select(item => item.RegNo)
                .FirstOrDefaultAsync();
        }

        private async Task EnsureRecentTableAsync()
        {
            var connection = _context.Database.GetDbConnection();
            await _context.Database.OpenConnectionAsync();
            try
            {
                await using var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT CASE WHEN OBJECT_ID('dbo.DocumentRecentPatients', 'U') IS NULL THEN 0 ELSE 1 END";
                if (Convert.ToInt32(await cmd.ExecuteScalarAsync()) != 1)
                    throw new DocumentRecentMigrationException();
            }
            finally { await _context.Database.CloseConnectionAsync(); }
        }

        public async Task<List<RegistrationAutoCompleteDto>> GetRecentPatients(int userId)
        {
            await EnsureRecentTableAsync();
            var ids = new List<long>();
            var connection = _context.Database.GetDbConnection();
            await _context.Database.OpenConnectionAsync();
            try
            {
                await using var cmd = connection.CreateCommand();
                cmd.CommandText = "SELECT TOP (8) PatientId FROM dbo.DocumentRecentPatients WHERE UserId = @userId ORDER BY SelectedAt DESC, PatientId DESC";
                cmd.Parameters.Add(new SqlParameter("@userId", userId));
                await using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync()) ids.Add(reader.GetInt64(0));
            }
            finally { await _context.Database.CloseConnectionAsync(); }
            var patients = await (from x in _context.Registrations.AsNoTracking()
                                  join g in _context.DbGenderMasters on x.GenderId equals g.GenderId into genders
                                  from g in genders.DefaultIfEmpty()
                                  where ids.Contains(x.RegId)
                                  select new RegistrationAutoCompleteDto
                                  {
                                      Id = x.RegId, FirstName = x.FirstName, MiddleName = x.MiddleName,
                                      LastName = x.LastName, RegNo = x.RegNo, MobileNo = x.MobileNo,
                                      AgeYear = x.AgeYear, DateofBirth = x.DateofBirth,
                                      Gender = g != null ? g.GenderName : null,
                                      PhotoInitials = (string.IsNullOrEmpty(x.FirstName) ? "" : x.FirstName.Substring(0, 1).ToUpper()) + (string.IsNullOrEmpty(x.LastName) ? "" : x.LastName.Substring(0, 1).ToUpper()),
                                      LastVisitDate = _context.Admissions.Where(a => a.RegId == x.RegId).Max(a => a.AdmissionDate)
                                  }).ToListAsync();
            return patients.OrderBy(p => ids.IndexOf(p.Id)).ToList();
        }

        public async Task<bool> RecordRecentPatient(int userId, long patientId)
        {
            await EnsureRecentTableAsync();
            if (!await _context.Registrations.AnyAsync(p => p.RegId == patientId)) return false;
            await using var transaction = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            await using var cmd = _context.Database.GetDbConnection().CreateCommand();
            cmd.Transaction = transaction.GetDbTransaction();
            cmd.CommandText = @"UPDATE dbo.DocumentRecentPatients WITH (UPDLOCK, SERIALIZABLE)
                SET SelectedAt = SYSUTCDATETIME() WHERE UserId = @userId AND PatientId = @patientId;
                IF @@ROWCOUNT = 0 INSERT dbo.DocumentRecentPatients(UserId, PatientId, SelectedAt)
                    VALUES (@userId, @patientId, SYSUTCDATETIME());
                DELETE FROM dbo.DocumentRecentPatients WHERE UserId = @userId AND PatientId NOT IN
                    (SELECT TOP (8) PatientId FROM dbo.DocumentRecentPatients WHERE UserId = @userId ORDER BY SelectedAt DESC, PatientId DESC);";
            cmd.Parameters.Add(new SqlParameter("@userId", userId));
            cmd.Parameters.Add(new SqlParameter("@patientId", patientId));
            await cmd.ExecuteNonQueryAsync();
            await transaction.CommitAsync();
            return true;
        }

    }

    public sealed class DocumentRecentMigrationException : Exception
    {
        public DocumentRecentMigrationException() : base("Document recent patients migration is required.") { }
    }
}
