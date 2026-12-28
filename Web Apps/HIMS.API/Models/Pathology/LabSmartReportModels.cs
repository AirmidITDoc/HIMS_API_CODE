using System.ComponentModel.DataAnnotations;

namespace HIMS.API.Models.Pathology
{
    /// <summary>Filters approved pathology reports for the offline smart-report builder.</summary>
    public sealed record LabSmartReportCandidateQuery
    {
        [Required]
        public DateTimeOffset FromDate { get; init; }

        [Required]
        public DateTimeOffset ToDate { get; init; }

        [MaxLength(50)]
        public string? Uhid { get; init; }

        [MaxLength(100)]
        public string? PatientName { get; init; }
    }

    /// <summary>Selects approved pathology report identifiers whose parameter results should be returned.</summary>
    public sealed record LabSmartReportResultsQuery
    {
        [Required]
        [MinLength(1)]
        [MaxLength(100)]
        public long[] ReportIds { get; init; } = Array.Empty<long>();
    }
}
