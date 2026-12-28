using HIMS.Data.DTO.Pathology;

namespace HIMS.Services.Pathlogy
{
    public interface ILabSmartReportService
    {
        Task<IReadOnlyList<LabSmartReportCandidateDto>> GetCandidatesAsync(
            DateTimeOffset fromDate,
            DateTimeOffset toDate,
            string? uhid,
            string? patientName,
            long unitId,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<LabSmartReportResultDto>?> GetResultsAsync(
            IReadOnlyCollection<long> reportIds,
            long unitId,
            CancellationToken cancellationToken);
    }
}
