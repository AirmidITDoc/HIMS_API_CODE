using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LinqToDB.Sql;
using System.Xml.Linq;

namespace HIMS.Data.DTO.Administration
{
    public class PathDispatchReportHistoryListDto
    {
        public long DispatchId { get; set; }
        public long DispatchModeId { get; set; }
        public string Name { get; set; }
        public long UnitId { get; set; }
        public string? HospitalName { get; set; }
        public string? Comments { get; set; }
        public long? DispatchBy { get; set; }
        public DateTime? DispatchOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public long LabPatientId { get; set; }
        public long OPD_IPD_Type { get; set; }
        public string? PatientName { get; set; }
        public string DoctorName { get; set; }
        public long? IsVerifyid { get; set; }
        public DateTime? IsVerifyedDate { get; set; }
        public bool? IsVerifySign { get; set; }
        public string? OutSourceLabName { get; set; }
        public bool? IsCompleted { get; set; }
        public long PathTestID { get; set; }
        public string? ServiceName { get; set; }
        public string? CreatedUser { get; set; }
        public string? Modifieduser { get; set; }
        public long? RefDocId { get; set; }
        public string? RefDoctorName { get; set; }




    }
    public class TestDispatchModelDto
    {
        public long TestId { get; set; }
        public string? TestName { get; set; }
        public string? Name { get; set; }
        public DateTime? DispatchOn { get; set; }
        public string? DispatchBy { get; set; }
    }


    public class ReportdispatchListDto
    {
        public long? DispatchId { get; set; }
        public long? LabPatientId { get; set; }
        public long? LabPatRegId { get; set; }
        public string? LabRequestNo { get; set; }
        public DateTime? RegDate { get; set; }
        public DateTime? RegTime { get; set; }
        public long? PrefixId { get; set; }
        public string? PrefixName { get; set; }
        public string? PatientName { get; set; }
        public long? GenderId { get; set; }
        public string? GenderName { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? MobileNo { get; set; }
        public long? UnitId { get; set; }
        public string? UnitName { get; set; }
        public long? DispatchModeId { get; set; }
        public long? RefDocId { get; set; }
        public string? RefDocName { get; set; }
        public string? Comments { get; set; }
        public string? DispatchModeName { get; set; }
        public long? DispatchBy { get; set; }
        public string? DispatchByName { get; set; }
        public DateTime? DispatchOn { get; set; }
        public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? TestCount { get; set; }
    }

    public class ReportDispatchListDto
    {
        public long LabPatientId { get; set; }
        public long PathReportId { get; set; }
        public string? LBL { get; set; }
        public string? PBillNo { get; set; }
        public string? BillNo { get; set; }
        public DateTime? PathDate { get; set; }
        public string? PatientType { get; set; }
        public DateTime? VADate { get; set; }
        public DateTime? VATime { get; set; }
        public string? LabRequestNo { get; set; }
        public string? PatientName { get; set; }
        public DateTime? DateofBirth { get; set; }
        public string? MobileNo { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public long OPDIPDType { get; set; }
        public string? GenderName { get; set; }
        public string? TestServiceName { get; set; }
        public string? TestCountStatus { get; set; }
        public long? IsVerifyid { get; set; }
        public string? VerifiedBy { get; set; }
        public DateTime? IsVerifyedDate { get; set; }
        public long? DispatchId { get; set; }
        public long? DispatchModeId { get; set; }
        public DateTime? DispatchOn { get; set; }
        public string? DispatchMode { get; set; }
        public string? DispatchByName { get; set; }
        public string? CreatedByName { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string? DispatchComments { get; set; }
        public int IsDispatched { get; set; }
    }
}
