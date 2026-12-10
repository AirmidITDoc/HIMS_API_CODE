using HIMS.Core.Domain.Grid;
using HIMS.Data.DTO.DocumentManagement;
using HIMS.Data.DTO.OPPatient;
using HIMS.Data.Models;
using System.Linq.Expressions;

namespace HIMS.Services.DocumentManagement
{
    public interface IDocumentUploadService
    {
        Task<List<RegistrationAutoCompleteDto>> SearchRegistration(string str);
        Task<List<DocumentFile>> GetDocumentsByCategoryAndAdmissionId(long AdmissionId, int CategoryId);
        Task<List<DocumentFile>> GetDocumentsByPatientId(long PatientId);
        Task<List<DocumentFile>> GetAllDocuments(int count = 50);
        Task<List<Admission>> GetRegistrationsByPatientId(long PatientId);
        Task<List<DocumentFile>> Add(List<DocumentFile> entity, int UserId, string Username);
        Task<DocumentFile?> GetBySavedFileName(string savedFileName);
        Task<DocumentFile?> GetById(long id);
        Task<bool> HasDocumentMetadataColumnsAsync();
        Task<bool> HasDocumentAuditTableAsync();
        Task<(List<DocumentFile> Items, int TotalCount)> SearchDocuments(long admissionId, long categoryId, string keyword, string kind, int page, int pageSize);
        Task<List<DocumentFolderStatistic>> GetFolderStatistics(long admissionId);
        Task<List<RegistrationAutoCompleteDto>> GetRecentPatients(int userId);
        Task<bool> RecordRecentPatient(int userId, long patientId);
        Task<bool> Rename(long id, string name, int userId, string userName);
        Task<bool> Move(long id, long categoryId, long admissionId, long patientId, int userId, string userName);
        Task<bool> Delete(long id, int userId, string userName);
        Task<(List<DocumentAuditLog> Items, int TotalCount)> GetAuditLogs(long patientId, long admissionId, int page, int pageSize);
        Task<string?> ValidateUploadSelection(
            long admissionId,
            long patientId,
            string registrationNo,
            string visitNo,
            long categoryId);
    }

    public class DocumentFolderStatistic
    {
        public long CategoryId { get; set; }
        public int DocumentCount { get; set; }
    }
}
