using HIMS.Data.DTO.Pathology;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HIMS.Services.Pathlogy
{
    public sealed class LabSmartReportService : ILabSmartReportService
    {
        private const int MaximumCandidateRows = 1000;
        private readonly HIMSDbContext _context;

        public LabSmartReportService(HIMSDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<LabSmartReportCandidateDto>> GetCandidatesAsync(
            DateTimeOffset fromDate,
            DateTimeOffset toDate,
            string? uhid,
            string? patientName,
            long unitId,
            CancellationToken cancellationToken)
        {
            DateTime start = ToDatabaseDate(fromDate);
            DateTime endExclusive = ToDatabaseDate(toDate).AddDays(1);
            string normalizedUhid = (uhid ?? string.Empty).Trim();
            string[] nameParts = (patientName ?? string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            string firstName = nameParts.FirstOrDefault() ?? string.Empty;
            string lastName = string.Join(' ', nameParts.Skip(1));
            var hospital = await _context.HospitalMasters
                .AsNoTracking()
                .Where(item => item.IsActive == true || item.IsActive == null)
                .OrderBy(item => item.HospitalId)
                .Select(item => new
                {
                    item.HospitalName,
                    item.HospitalAddress,
                    item.City,
                    item.Pin,
                    item.Phone,
                    item.EmailId,
                    item.WebSiteInfo
                })
                .FirstOrDefaultAsync(cancellationToken);

            var rows = await (
                from header in _context.TPathologyReportHeaders.AsNoTracking()
                join patient in _context.TLabPatientRegistrations.AsNoTracking()
                    on header.OpdIpdId equals patient.LabPatientId
                join service in _context.ServiceMasters.AsNoTracking()
                    on header.PathTestId equals service.ServiceId into serviceMatches
                from service in serviceMatches.DefaultIfEmpty()
                join category in _context.MPathCategoryMasters.AsNoTracking()
                    on header.CategoryId equals category.CategoryId into categoryMatches
                from category in categoryMatches.DefaultIfEmpty()
                join gender in _context.DbGenderMasters.AsNoTracking()
                    on patient.GenderId equals gender.GenderId into genderMatches
                from gender in genderMatches.DefaultIfEmpty()
                where header.UnitId == unitId
                      && patient.UnitId == unitId
                      && header.OpdIpdType == 4
                      && header.IsCancelled == 0
                      && header.IsCompleted == true
                      && header.IsVerifySign == true
                      && header.PathDate >= start
                      && header.PathDate < endExclusive
                      && (normalizedUhid == string.Empty
                          || (patient.LabRequestNo != null && patient.LabRequestNo.Contains(normalizedUhid)))
                      && (firstName == string.Empty
                          || (patient.FirstName != null && patient.FirstName.StartsWith(firstName)))
                      && (lastName == string.Empty
                          || (patient.LastName != null && patient.LastName.StartsWith(lastName)))
                orderby header.PathDate descending
                select new
                {
                    header.PathReportId,
                    header.PathTestId,
                    patient.LabPatientId,
                    patient.FirstName,
                    patient.MiddleName,
                    patient.LastName,
                    patient.LabRequestNo,
                    patient.AgeYear,
                    patient.AgeMonth,
                    patient.AgeDay,
                    GenderName = gender == null ? null : gender.GenderName,
                    ServiceName = service == null ? null : service.ServiceName,
                    CategoryName = category == null ? null : category.CategoryName,
                    header.DoctorName,
                    header.PathDate,
                    header.ReportDate,
                    header.IsCompleted,
                    header.IsVerifySign
                })
                .Take(MaximumCandidateRows)
                .ToListAsync(cancellationToken);

            return rows.Select(row => new LabSmartReportCandidateDto(
                row.PathReportId,
                row.PathTestId,
                row.LabPatientId,
                JoinNames(row.FirstName, row.MiddleName, row.LastName),
                row.LabRequestNo ?? string.Empty,
                row.ServiceName ?? "Laboratory test",
                row.CategoryName ?? string.Empty,
                row.DoctorName ?? string.Empty,
                JoinAgeAndGender(row.AgeYear, row.AgeMonth, row.AgeDay, row.GenderName),
                row.GenderName ?? string.Empty,
                ToDateTimeOffset(row.PathDate),
                ToDateTimeOffset(row.ReportDate),
                row.IsCompleted == true,
                row.IsVerifySign == true,
                hospital?.HospitalName ?? "Hospital",
                JoinNames(hospital?.HospitalAddress, hospital?.City, hospital?.Pin),
                hospital?.Phone ?? string.Empty,
                hospital?.EmailId ?? string.Empty,
                hospital?.WebSiteInfo ?? string.Empty)).ToList();
        }

        public async Task<IReadOnlyList<LabSmartReportResultDto>?> GetResultsAsync(
            IReadOnlyCollection<long> reportIds,
            long unitId,
            CancellationToken cancellationToken)
        {
            long[] distinctReportIds = reportIds
                .Where(id => id > 0)
                .Distinct()
                .ToArray();
            if (distinctReportIds.Length == 0)
                return Array.Empty<LabSmartReportResultDto>();

            List<long> authorizedReportIds = await _context.TPathologyReportHeaders
                .AsNoTracking()
                .Where(header => distinctReportIds.Contains(header.PathReportId)
                                 && header.UnitId == unitId
                                 && header.OpdIpdType == 4
                                 && header.IsCancelled == 0
                                 && header.IsCompleted == true
                                 && header.IsVerifySign == true)
                .Select(header => header.PathReportId)
                .ToListAsync(cancellationToken);

            if (authorizedReportIds.Count != distinctReportIds.Length)
                return null;

            var rows = await _context.MLvwRetrievePathologyResultUpdateLabageWises
                .AsNoTracking()
                .Where(result => result.PathReportId.HasValue
                                 && authorizedReportIds.Contains(result.PathReportId.Value)
                                 && result.UnitId == unitId)
                .OrderBy(result => result.PathReportId)
                .ThenBy(result => result.PrintOrder)
                .ToListAsync(cancellationToken);

            return rows.Select(row => new LabSmartReportResultDto(
                row.PathReportId!.Value,
                row.ParameterId,
                row.PathReportdetid,
                row.TestName ?? string.Empty,
                row.PrintTestName ?? string.Empty,
                row.CategoryName ?? string.Empty,
                row.ParameterName ?? string.Empty,
                row.PrintParameterName ?? string.Empty,
                row.ResultValue ?? string.Empty,
                row.NormalRange ?? string.Empty,
                row.MinValue,
                row.MaxValue,
                row.PrintOrder,
                row.MachineName ?? string.Empty,
                row.TechniqueName ?? string.Empty,
                row.ParaBoldFlag ?? string.Empty)).ToList();
        }

        private static DateTime ToDatabaseDate(DateTimeOffset value) =>
            new(value.Year, value.Month, value.Day, 0, 0, 0, DateTimeKind.Unspecified);

        private static DateTimeOffset? ToDateTimeOffset(DateTime? value) =>
            value.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(value.Value, DateTimeKind.Unspecified), TimeSpan.Zero)
                : null;

        private static string JoinNames(params string?[] values) =>
            string.Join(' ', values.Where(value => !string.IsNullOrWhiteSpace(value)));

        private static string JoinAgeAndGender(
            string? ageYear,
            string? ageMonth,
            string? ageDay,
            string? genderName)
        {
            string age = JoinNames(
                !string.IsNullOrWhiteSpace(ageYear) ? $"{ageYear}Y" : null,
                !string.IsNullOrWhiteSpace(ageMonth) ? $"{ageMonth}M" : null,
                !string.IsNullOrWhiteSpace(ageDay) ? $"{ageDay}D" : null);
            return string.Join(" / ", new[] { age, genderName }
                .Where(value => !string.IsNullOrWhiteSpace(value)));
        }
    }
}
