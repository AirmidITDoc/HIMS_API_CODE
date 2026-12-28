namespace HIMS.Data.DTO.Pathology
{
    /// <summary>Represents an approved pathology report available to the smart-report builder.</summary>
    public sealed record LabSmartReportCandidateDto(
        long PathReportId,
        long? PathTestId,
        long LabPatientId,
        string PatientName,
        string LabRequestNo,
        string ServiceName,
        string CategoryName,
        string DoctorName,
        string AgeGender,
        string GenderName,
        DateTimeOffset? TestDate,
        DateTimeOffset? ReportDate,
        bool IsCompleted,
        bool IsVerifySign,
        string HospitalName,
        string HospitalAddress,
        string HospitalContact,
        string HospitalEmail,
        string HospitalWebsite);

    /// <summary>Represents an approved parameter-level pathology result used by an offline smart report.</summary>
    public sealed record LabSmartReportResultDto(
        long PathReportId,
        long ParameterId,
        long PathReportDetailId,
        string TestName,
        string PrintTestName,
        string CategoryName,
        string ParameterName,
        string PrintParameterName,
        string ResultValue,
        string NormalRange,
        float? MinValue,
        float? MaxValue,
        long? PrintOrder,
        string MachineName,
        string TechniqueName,
        string ParaBoldFlag);
}
