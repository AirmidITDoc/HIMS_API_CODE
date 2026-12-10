using HIMS.Core.Domain.Grid;
using HIMS.Core.Infrastructure;
using HIMS.Data;
using HIMS.Data.DataProviders;
using HIMS.Data.DTO.Administration;
using HIMS.Data.DTO.DocumentManagement;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Extensions;
using HIMS.Data.Models;
using LinqToDB;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Data;
using System.Linq.Expressions;
using System.Text.Json;
using WkHtmlToPdfDotNet;

namespace HIMS.Services.DocumentManagement
{
    public partial class DocumentUploadService : IDocumentUploadService
    {
        private readonly HIMSDbContext _context;
        private bool? _documentMetadataAvailable;
        private static readonly SemaphoreSlim MetadataSchemaGate = new(1, 1);
        private static bool? _sharedDocumentMetadataAvailable;
        private static DateTime _sharedDocumentMetadataCheckedAtUtc;
        private static readonly TimeSpan MetadataSchemaCacheDuration = TimeSpan.FromSeconds(30);

        public DocumentUploadService(HIMSDbContext context)
        {
            _context = context;
        }
        public virtual async Task<List<DocumentFile>> GetAllDocuments(int count = 50)
        {
            if (!await HasDocumentMetadataColumnsAsync())
                return await (from d in _context.DocumentFiles
                              join a in _context.Admissions on d.AdmissionId equals a.AdmissionId
                              join c in _context.DocumentCategories on d.DocCatId equals c.Id
                              where !d.IsDeleted
                              select new DocumentFile
                              {
                                  CategoryName = c.DocCategory,
                                  Id = d.Id,
                                  AdmissionId = d.AdmissionId,
                                  DocCatId = d.DocCatId,
                                  OrgFileName = d.OrgFileName,
                                  SavedFileName = d.SavedFileName,
                                  FileTags = d.FileTags,
                                  CreatedDate = d.CreatedDate,
                                  DocNo = d.DocNo,
                                  FileKind = d.FileKind,
                                  FileSize = d.FileSize
                              }).Take(count).ToListAsync();

            var qry = from d in _context.DocumentFiles
                      join a in _context.Admissions on d.AdmissionId equals a.AdmissionId
                      join c in _context.DocumentCategories on d.DocCatId equals c.Id
                      where !d.IsDeleted
                      select new DocumentFile()
                      {
                          CategoryName = c.DocCategory,
                          Id = d.Id,
                          AdmissionId = d.AdmissionId,
                          DocCatId = d.DocCatId,
                          OrgFileName = d.OrgFileName,
                          SavedFileName = d.SavedFileName,
                          FileTags = d.FileTags,
                          DocNo = d.DocNo,
                          FileKind = d.FileKind,
                          FileSize = d.FileSize,
                          CreatedDate = d.CreatedDate,
                          PatientId = d.PatientId,
                          RegistrationNo = d.RegistrationNo,
                          VisitNo = d.VisitNo,
                          OriginalFileName = d.OriginalFileName,
                          PhysicalStoragePath = d.PhysicalStoragePath,
                          DocumentType = d.DocumentType,
                          UploadedBy = d.UploadedBy,
                          UploadDateTime = d.UploadDateTime,
                          FileExtension = d.FileExtension,
                          ScanUploadSource = d.ScanUploadSource,
                      };
            return await qry.Take(count).ToListAsync();
        }
        public virtual async Task<List<DocumentFile>> GetDocumentsByCategoryAndAdmissionId(long AdmissionId, int CategoryId)
        {
            if (!await HasDocumentMetadataColumnsAsync())
            {
                var legacyQuery = from d in _context.DocumentFiles
                                  join a in _context.Admissions on d.AdmissionId equals a.AdmissionId
                                  join c in _context.DocumentCategories on d.DocCatId equals c.Id
                                  where d.AdmissionId == AdmissionId && !d.IsDeleted
                                  select new DocumentFile
                                  {
                                      CategoryName = c.DocCategory,
                                      Id = d.Id,
                                      AdmissionId = d.AdmissionId,
                                      DocCatId = d.DocCatId,
                                      OrgFileName = d.OrgFileName,
                                      SavedFileName = d.SavedFileName,
                                      FileTags = d.FileTags,
                                      CreatedDate = d.CreatedDate,
                                      DocNo = d.DocNo,
                                      FileKind = d.FileKind,
                                      FileSize = d.FileSize
                                  };
                if (CategoryId > 0)
                    legacyQuery = legacyQuery.Where(x => x.DocCatId == CategoryId);
                return await legacyQuery.ToListAsync();
            }

            var qry = from d in _context.DocumentFiles
                      join a in _context.Admissions on d.AdmissionId equals a.AdmissionId
                      join c in _context.DocumentCategories on d.DocCatId equals c.Id
                      where d.AdmissionId == AdmissionId && !d.IsDeleted
                      select new DocumentFile()
                      {
                          CategoryName = c.DocCategory,
                          OrgFileName = d.OrgFileName,
                          FileTags = d.FileTags,
                          DocNo = d.DocNo,
                          FileKind = d.FileKind,
                          FileSize = d.FileSize,
                          CreatedDate = d.CreatedDate,
                          DocCatId = d.DocCatId,
                          SavedFileName = d.SavedFileName,
                          Id = d.Id,
                          AdmissionId = d.AdmissionId,
                          PatientId = d.PatientId,
                          RegistrationNo = d.RegistrationNo,
                          VisitNo = d.VisitNo,
                          OriginalFileName = d.OriginalFileName,
                          PhysicalStoragePath = d.PhysicalStoragePath,
                          DocumentType = d.DocumentType,
                          UploadedBy = d.UploadedBy,
                          UploadDateTime = d.UploadDateTime,
                          FileExtension = d.FileExtension,
                          ScanUploadSource = d.ScanUploadSource
                      };
            if (CategoryId > 0)
                qry = qry.Where(x => x.DocCatId == CategoryId);
            return await qry.ToListAsync();
        }
        public virtual async Task<List<DocumentFile>> GetDocumentsByPatientId(long PatientId)
        {
            if (!await HasDocumentMetadataColumnsAsync())
                return await (from d in _context.DocumentFiles
                              join a in _context.Admissions on d.AdmissionId equals a.AdmissionId
                              join c in _context.DocumentCategories on d.DocCatId equals c.Id
                              where a.RegId == PatientId && !d.IsDeleted
                              select new DocumentFile
                              {
                                  CategoryName = c.DocCategory,
                                  Id = d.Id,
                                  AdmissionId = d.AdmissionId,
                                  DocCatId = d.DocCatId,
                                  OrgFileName = d.OrgFileName,
                                  SavedFileName = d.SavedFileName,
                                  FileTags = d.FileTags,
                                  CreatedDate = d.CreatedDate,
                                  DocNo = d.DocNo,
                                  FileKind = d.FileKind,
                                  FileSize = d.FileSize
                              }).ToListAsync();

            var qry = from d in _context.DocumentFiles
                      join a in _context.Admissions on d.AdmissionId equals a.AdmissionId
                      join c in _context.DocumentCategories on d.DocCatId equals c.Id
                      where a.RegId == PatientId && !d.IsDeleted
                      select new DocumentFile()
                      {
                          CategoryName = c.DocCategory,
                          OrgFileName = d.OrgFileName,
                          FileTags = d.FileTags,
                          DocNo = d.DocNo,
                          FileKind = d.FileKind,
                          FileSize = d.FileSize,
                          CreatedDate = d.CreatedDate,
                          DocCatId = d.DocCatId,
                          SavedFileName = d.SavedFileName,
                          Id = d.Id,
                          AdmissionId = d.AdmissionId,
                          PatientId = d.PatientId,
                          RegistrationNo = d.RegistrationNo,
                          VisitNo = d.VisitNo,
                          OriginalFileName = d.OriginalFileName,
                          PhysicalStoragePath = d.PhysicalStoragePath,
                          DocumentType = d.DocumentType,
                          UploadedBy = d.UploadedBy,
                          UploadDateTime = d.UploadDateTime,
                          FileExtension = d.FileExtension,
                          ScanUploadSource = d.ScanUploadSource
                      };
            return await qry.ToListAsync();
        }
        public virtual async Task<List<RegistrationAutoCompleteDto>> SearchRegistration(string str)
        {
            str = string.Join(" ", (str ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)).Trim();
            if (str.Length == 0) return new List<RegistrationAutoCompleteDto>();
            IQueryable<Registration> patients = _context.Registrations.AsNoTracking();
            if (str.All(char.IsDigit))
            {
                patients = patients.Where(x =>
                    (x.RegNo ?? "").StartsWith(str) ||
                    (x.MobileNo ?? "").StartsWith(str));
            }
            else
            {
                patients = patients.Where(x =>
                    ((x.FirstName ?? "") + " " + (string.IsNullOrEmpty(x.MiddleName) ? "" : x.MiddleName + " ") + (x.LastName ?? "")).Contains(str) ||
                    (x.FirstName ?? "").Contains(str) ||
                    (x.LastName ?? "").Contains(str) ||
                    (x.RegNo ?? "").Contains(str) ||
                    ((x.RegPrefix ?? "") + (x.RegNo ?? "")).Contains(str));
            }
            var qry = from x in patients
                      join g in _context.DbGenderMasters on x.GenderId equals g.GenderId into genderGroup
                      from g in genderGroup.DefaultIfEmpty()
                      orderby x.RegNo
                      select new RegistrationAutoCompleteDto
                      {
                          FirstName = x.FirstName,
                          Id = x.RegId,
                          LastName = x.LastName,
                          MiddleName = x.MiddleName,
                          RegNo = x.RegNo,
                          MobileNo = x.MobileNo,
                          AgeYear = x.AgeYear,
                          DateofBirth = x.DateofBirth,
                          Gender = g != null ? g.GenderName : null,
                          PhotoInitials = (string.IsNullOrEmpty(x.FirstName) ? "" : x.FirstName.Substring(0, 1).ToUpper()) + (string.IsNullOrEmpty(x.LastName) ? "" : x.LastName.Substring(0, 1).ToUpper()),
                          LastVisitDate = _context.Admissions.Where(a => a.RegId == x.RegId).Max(a => a.AdmissionDate)
                      };
            return await qry.Take(25).ToListAsync();
        }
        public virtual async Task<List<Admission>> GetRegistrationsByPatientId(long PatientId)
        {
            return await _context.Admissions.AsNoTracking()
                .Where(x => x.RegId == PatientId)
                .OrderByDescending(x => x.AdmissionDate)
                .ThenByDescending(x => x.AdmissionId)
                .Select(x => new Admission
                {
                    AdmissionId = x.AdmissionId,
                    AdmissionDate = x.AdmissionDate,
                    Ipdno = x.Ipdno,
                    Ipnumber = x.Ipnumber,
                    RegId = x.RegId,
                    PatientTypeId = x.PatientTypeId
                }).ToListAsync();
        }
        public async Task<List<DocumentFile>> Add(List<DocumentFile> entity, int UserId, string Username)
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var connection = (SqlConnection)_context.Database.GetDbConnection();
                var sqlTransaction = (SqlTransaction)transaction.GetDbTransaction();

                foreach (var categoryId in entity.Select(item => item.DocCatId).Distinct().OrderBy(id => id))
                    if (await DocumentCategoryLock.LockAsync(_context, categoryId) != true)
                        throw new ArgumentException("DocCatId is invalid.");

                foreach (var entityItem in entity)
                {
                    var addParameters = new SqlParameter[]
                    {
                        new("@AdmissionId", SqlDbType.BigInt) { Value = entityItem.AdmissionId },
                        new("@DocCatId", SqlDbType.BigInt) { Value = entityItem.DocCatId },
                        new("@OrgFileName", SqlDbType.NVarChar,250) { Value = entityItem.OrgFileName },
                        new("@SavedFileName", SqlDbType.NVarChar,250) { Value = entityItem.SavedFileName },
                        new("@FileTags", SqlDbType.NVarChar,250) { Value = (object?)entityItem.FileTags ?? DBNull.Value },
                        new("@CreatedBy", SqlDbType.Int) { Value = UserId },
                        new("@FileKing", SqlDbType.NVarChar,50) { Value = entityItem.FileKind },
                        new("@FileSize", SqlDbType.NVarChar,50) { Value = entityItem.FileSize }
                    };

                    DataTable dt = new();
                    await using (var command = connection.CreateCommand())
                    {
                        command.Transaction = sqlTransaction;
                        command.CommandTimeout = 180;
                        command.CommandType = CommandType.StoredProcedure;
                        command.CommandText = "AddDocuments";
                        command.Parameters.AddRange(addParameters);
                        await using var reader = await command.ExecuteReaderAsync();
                        dt.Load(reader);
                    }
                    if (dt.Rows.Count == 0)
                        throw new InvalidOperationException("AddDocuments did not return a document identifier.");

                    entityItem.Id = dt.Rows[0][0].ToInt();
                    entityItem.DocNo = dt.Rows[0][1].ConvertToString();

                    var metadataParameters = new[]
                    {
                        new SqlParameter("@Id", SqlDbType.BigInt) { Value = entityItem.Id },
                        new SqlParameter("@PatientId", SqlDbType.BigInt) { Value = entityItem.PatientId ?? (object)DBNull.Value },
                        new SqlParameter("@RegistrationNo", SqlDbType.NVarChar, 120) { Value = entityItem.RegistrationNo ?? (object)DBNull.Value },
                        new SqlParameter("@VisitNo", SqlDbType.NVarChar, 120) { Value = entityItem.VisitNo ?? (object)DBNull.Value },
                        new SqlParameter("@OriginalFileName", SqlDbType.NVarChar, 250) { Value = entityItem.OriginalFileName ?? (object)DBNull.Value },
                        new SqlParameter("@PhysicalStoragePath", SqlDbType.NVarChar, 1000) { Value = entityItem.PhysicalStoragePath ?? (object)DBNull.Value },
                        new SqlParameter("@DocumentType", SqlDbType.NVarChar, 100) { Value = entityItem.DocumentType ?? (object)DBNull.Value },
                        new SqlParameter("@UploadedBy", SqlDbType.NVarChar, 150) { Value = entityItem.UploadedBy ?? (object)DBNull.Value },
                        new SqlParameter("@UploadDateTime", SqlDbType.DateTime) { Value = entityItem.UploadDateTime ?? (object)DBNull.Value },
                        new SqlParameter("@FileExtension", SqlDbType.NVarChar, 20) { Value = entityItem.FileExtension ?? (object)DBNull.Value },
                        new SqlParameter("@ScanUploadSource", SqlDbType.NVarChar, 50) { Value = entityItem.ScanUploadSource ?? (object)DBNull.Value },
                        new SqlParameter("@CreatedDate", SqlDbType.DateTime) { Value = entityItem.CreatedDate }
                    };

                    await using (var command = connection.CreateCommand())
                    {
                        command.Transaction = sqlTransaction;
                        command.CommandText =
                            @"UPDATE dbo.DocumentFiles SET
                                PatientId = @PatientId,
                                RegistrationNo = @RegistrationNo,
                                VisitNo = @VisitNo,
                                OriginalFileName = @OriginalFileName,
                                PhysicalStoragePath = @PhysicalStoragePath,
                                DocumentType = @DocumentType,
                                UploadedBy = @UploadedBy,
                                UploadDateTime = @UploadDateTime,
                                FileExtension = @FileExtension,
                                ScanUploadSource = @ScanUploadSource,
                                CreatedDate = @CreatedDate
                              WHERE Id = @Id";
                        command.Parameters.AddRange(metadataParameters);
                        if (await command.ExecuteNonQueryAsync() != 1)
                            throw new InvalidOperationException(
                                $"Document metadata was not updated for document {entityItem.Id}.");
                    }
                }

                var categoryPaths = new Dictionary<long, string?>();
                foreach (var categoryId in entity.Select(item => item.DocCatId).Distinct())
                    categoryPaths[categoryId] = await GetCategoryPathAsync(categoryId);

                _context.DocumentAuditLogs.AddRange(entity.Select(item => new DocumentAuditLog
                {
                    DocumentId = item.Id,
                    AdmissionId = item.AdmissionId,
                    PatientId = item.PatientId,
                    RegistrationNo = item.RegistrationNo,
                    VisitNo = item.VisitNo,
                    Action = "Uploaded",
                    FileName = item.OrgFileName,
                    Details = JsonSerializer.Serialize(new
                    {
                        CategoryId = item.DocCatId,
                        Category = categoryPaths.GetValueOrDefault(item.DocCatId),
                        StoredFileName = item.SavedFileName,
                        Source = item.ScanUploadSource,
                        FileSize = item.FileSize
                    }),
                    ActionById = UserId,
                    ActionByName = Username,
                    ActionDate = AppTime.Now
                }));
                await _context.SaveChangesAsync(UserId, Username);
                await transaction.CommitAsync();
                return entity;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<DocumentFile?> GetBySavedFileName(string savedFileName)
        {
            if (string.IsNullOrWhiteSpace(savedFileName) || savedFileName.Length > 250)
                return null;

            var matches = await DocumentProjection(await HasDocumentMetadataColumnsAsync())
                .Where(file => file.SavedFileName == savedFileName).Take(2).ToListAsync();
            return matches.Count == 1 ? matches[0] : null;
        }

        public async Task<string?> ValidateUploadSelection(
            long admissionId,
            long patientId,
            string registrationNo,
            string visitNo,
            long categoryId)
        {
            var admission = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
                _context.Admissions.AsNoTracking()
                .Where(item => item.AdmissionId == admissionId)
                .Select(item => new { item.RegId, item.Ipdno, item.Ipnumber }));
            if (admission == null)
                return "AdmissionId is invalid.";
            if (!admission.RegId.HasValue || admission.RegId.Value != patientId)
                return "PatientId does not belong to the selected admission.";
            var requestedVisitNo = visitNo?.Trim();
            if (string.IsNullOrWhiteSpace(requestedVisitNo) ||
                (!string.Equals(admission.Ipdno?.Trim(), requestedVisitNo, StringComparison.OrdinalIgnoreCase) &&
                 !string.Equals(
                     admission.Ipnumber?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                     requestedVisitNo,
                     StringComparison.OrdinalIgnoreCase)))
                return "VisitNo does not belong to the selected admission.";

            var registeredNo = await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.FirstOrDefaultAsync(
                _context.Registrations.AsNoTracking()
                .Where(item => item.RegId == patientId)
                .Select(item => item.RegNo));
            if (string.IsNullOrWhiteSpace(registeredNo) ||
                !string.Equals(registeredNo.Trim(), registrationNo.Trim(), StringComparison.OrdinalIgnoreCase))
                return "RegistrationNo does not belong to the selected patient.";

            if (!await Microsoft.EntityFrameworkCore.EntityFrameworkQueryableExtensions.AnyAsync(
                    _context.DocumentCategories.AsNoTracking().Where(item => item.Id == categoryId && item.IsActive && !item.IsDeleted)))
                return "DocCatId is invalid.";

            return null;
        }

        public async Task<bool> HasDocumentMetadataColumnsAsync()
        {
            if (_documentMetadataAvailable.HasValue)
                return _documentMetadataAvailable.Value;
            var checkedAt = _sharedDocumentMetadataCheckedAtUtc;
            var available = _sharedDocumentMetadataAvailable;
            if (available.HasValue &&
                DateTime.UtcNow - checkedAt < MetadataSchemaCacheDuration)
            {
                _documentMetadataAvailable = available;
                return available.Value;
            }

            await MetadataSchemaGate.WaitAsync();
            try
            {
                if (_sharedDocumentMetadataAvailable.HasValue &&
                    DateTime.UtcNow - _sharedDocumentMetadataCheckedAtUtc < MetadataSchemaCacheDuration)
                {
                    _documentMetadataAvailable = _sharedDocumentMetadataAvailable;
                    return _documentMetadataAvailable.Value;
                }

                var connection = _context.Database.GetDbConnection();
                var closeConnection = connection.State != ConnectionState.Open;
                if (closeConnection)
                    await connection.OpenAsync();
                try
                {
                    await using var command = connection.CreateCommand();
                    command.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();
                    command.CommandText =
                        @"SELECT CASE WHEN
                            COL_LENGTH('dbo.DocumentFiles', 'PatientId') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'RegistrationNo') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'VisitNo') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'OriginalFileName') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'PhysicalStoragePath') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'DocumentType') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'UploadedBy') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'UploadDateTime') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'FileExtension') IS NOT NULL AND
                            COL_LENGTH('dbo.DocumentFiles', 'ScanUploadSource') IS NOT NULL
                          THEN 1 ELSE 0 END";
                    _documentMetadataAvailable = Convert.ToInt32(
                        await command.ExecuteScalarAsync(),
                        System.Globalization.CultureInfo.InvariantCulture) == 1;
                    _sharedDocumentMetadataAvailable = _documentMetadataAvailable;
                    _sharedDocumentMetadataCheckedAtUtc = DateTime.UtcNow;
                    return _documentMetadataAvailable.Value;
                }

                finally
                {
                    if (closeConnection && connection.State == ConnectionState.Open)
                        await connection.CloseAsync();
                }
            }
            finally
            {
                MetadataSchemaGate.Release();
            }
        }

        public async Task<bool> HasDocumentAuditTableAsync()
        {
            var connection = _context.Database.GetDbConnection();
            var closeConnection = connection.State != ConnectionState.Open;
            if (closeConnection) await connection.OpenAsync();
            try
            {
                await using var command = connection.CreateCommand();
                command.Transaction = _context.Database.CurrentTransaction?.GetDbTransaction();
                command.CommandText =
                    "SELECT CASE WHEN OBJECT_ID('dbo.DocumentAuditLog', 'U') IS NULL THEN 0 ELSE 1 END";
                return Convert.ToInt32(await command.ExecuteScalarAsync(),
                    System.Globalization.CultureInfo.InvariantCulture) == 1;
            }
            finally
            {
                if (closeConnection && connection.State == ConnectionState.Open)
                    await connection.CloseAsync();
            }
        }
    }
}
