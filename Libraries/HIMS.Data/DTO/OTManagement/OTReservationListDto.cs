using System.Xml.Linq;

namespace HIMS.Data.DTO.OTManagement
{
    public class OTReservationListDto
    {

        public long OTReservationId { get; set; }
        public string ReservationDate { get; set; }
        public string ReservationTime { get; set; }
        public string OTReservationDateTime { get; set; }
        public string OTReservationNo { get; set; }
        public long? OpIpId { get; set; }
        public byte? OpIpType { get; set; }
        public string? BloodGroup { get; set; }
        public long? CategoryType { get; set; }
        public long? Ottable { get; set; }
        public string? TypeName { get; set; }
        public string? Duration { get; set; }
        public long? OttableId { get; set; }
        public string? OTTableName { get; set; }
        public string? SurgeryDate { get; set; }
        public string EstimateTime { get; set; }
        public string? Comments { get; set; }
        public bool? Pacrequired { get; set; }
        public bool? EquipmentsRequired { get; set; }
        public bool? ClearanceMedical { get; set; }
        public bool? ClearanceFinancial { get; set; }
        public bool? Infective { get; set; }
        public long? Createdby { get; set; }
        public string? UserName { get; set; }
        public string VisitDate { get; set; }
        public string? OPDNo { get; set; }
        public string PatientName { get; set; }
        public string RoomName { get; set; }
        public string? BedName { get; set; }
        public string RegNo { get; set; }
        public string? Instruction { get; set; }
        public long? SurgeonId { get; set; }
        public long? SurgeonId1 { get; set; }
        public long? AnesthTypeId { get; set; }
        public long? AnestheticsDrID { get; set; }
        public long? AnestheticsDrID1 { get; set; }
        public string? DoctorName { get; set; }
        public string? MobileNo { get; set; }
        public string? AgeYear { get; set; }
        public string? AgeMonth { get; set; }
        public string? AgeDay { get; set; }
        public string? DepartmentName { get; set; }
        public string? TariffName { get; set; }
        public string? CompanyName { get; set; }
        public string? PatientType { get; set; }
        public string? GenderName { get; set; }
        public long? OTRequestId { get; set; }
        public long? OTCheckInId { get; set; }
        public byte? CheckInOut { get; set; }
        public long OTPreOperationId { get; set; }
        public long OTInOperationId { get; set; }
        public long AnesthesiaId { get; set; }
        public bool? IsAnaesthetistPaid { get; set; }
        public bool? IsMaterialReplacement { get; set; }
        public int? AnesthesiaType { get; set; }
        public string SurgeryFromTime { get; set; }
        public string SurgeryEndTime { get; set; }
        public long ConsentId { get; set; }
       

    }

   
    public class OTRequestDetailsListSearchDto
    {
        public long OTRequestId { get; set; }
        public string OTRequestDateTime { get; set; }
        public string PatientName { get; set; }
        public string MobileNo { get; set; }
        public string GenderName { get; set; }
        public long ReservationOTRequestId { get; set; }
        public long OTReservationId { get; set; }
        public string OPIPType { get; set; }
        public long OPIPID { get; set; }
        public string RegNo { get; set; }
       public bool IsCancelled { get; set; }

    }
    public class requestAttendentListDto
    {
        public long OTReservationId { get; set; }
        public long DoctorTypeId { get; set; }
        public string DoctorType { get; set; }
        public long DoctorId { get; set; }
        public string DoctorName { get; set; }


    }
    public class ReservationSurgeryDetailListDto
    {
        public long OTReservationId { get; set; }
        public long SurgeryCategoryId { get; set; }
        public string SurgeryCategoryName { get; set; }
        public long SurgeryId { get; set; }
        public string SurgeryName { get; set; }
        public string SurgeryPart { get; set; }
        public string SurgeryFromTime { get; set; }
        public string SurgeryEndTime { get; set; }
        public string SurgeryDuration { get; set; }
        public string IsPrimary { get; set; }
        public long SurgeonId { get; set; }
        public string SurgeonName { get; set; }
        public long AnesthetistId { get; set; }
        public string AnestheticsName { get; set; }



    }

    public class OtCalendarDto
    {
        public long OtreservationId { get; set; }
        public byte OPIPType { get; set; }
        public long? Opipid { get; set; }
        public long? OPIPID { get; set; }
        public long OtTableId { get; set; }
        public string OtTableName { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PatientName { get; set; }
        public string MobileNo { get; set; }

        public string SurgeryName { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }

        public string DepartmentName { get; set; }
        public string CompanyName { get; set; }
        public string RegNo { get; set; }

        public string BedName { get; set; }
        public string RoomName { get; set; }
        public string DoctorName { get; set; }

        public long? OTCheckListId { get; set; }
        public long? OTCheckInId { get; set; }
        public long? AnaesthesiaClearanceId { get; set; }
        public long? MaterialConsumptionId { get; set; }
        public long? AnesthesiaId { get; set; }
    }


    public class OtListCalendarDto
    {
        public long OtreservationId { get; set; }
        public byte OPIPType { get; set; }
        public long? OPIPID { get; set; }
        public long OtTableId { get; set; }
        public string OtTableName { get; set; }

        public DateTime Start { get; set; }
        public DateTime End { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PatientName { get; set; }
        public string MobileNo { get; set; }

        public string SurgeryName { get; set; }
        public string Title { get; set; }
        public string Status { get; set; }

        public string DepartmentName { get; set; }
        public string CompanyName { get; set; }
        public string RegNo { get; set; }

        public string BedName { get; set; }
        public string RoomName { get; set; }
        public string ConsultantDoctorName { get; set; }

        public long? OTCheckListId { get; set; }
        public long? OTCheckInId { get; set; }
        public long? AnaesthesiaClearanceId { get; set; }
        public long? MaterialConsumptionId { get; set; }
        public long? AnesthesiaId { get; set; }
        public long? OTPostNotesId { get; set; }


        public  string? BloodGroup { get; set; }
        public long? CategoryTypeId { get; set; }
        public string? EstimateTime { get; set; }
        public bool? IsCancelled { get; set; }
        public long? DepartmentId { get; set; }
        public long? CompanyId { get; set; }
        public long? RegId { get; set; }
        public long? SurgeryCategoryId { get; set; }
        public long? SurgeryId { get; set; }
        public string? SurgeryPart { get; set; }
        public DateTime? SurgeryFromTime { get; set; }
        public DateTime? SurgeryEndTime { get; set; }
        public double? SurgeryDuration { get; set; }
        public bool? IsPrimary { get; set; }
        public long? SurgeonId { get; set; }
        public string? SurgeonName { get; set; }
        public long? AnesthetistId { get; set; }
        public string? AnesthesiaName { get; set; }
        public string? SurgeryType { get; set; }
        public long? OTBillingId { get; set; }
        public string? AnesthesiaType { get; set; }
        public int? AnesthesiaTypeId { get; set; }
        public long? BedId { get; set; }
        public long? RoomId { get; set; }
        public string? CategoryType { get; set; }

        public string? AdmissionDate { get; set; }
        public string? AgeGender { get; set; }
        public long? SubSpecialtyId { get; set; }
        public string? SubSpecialtyName { get; set; }
        public long? SpecialtyId { get; set; }
        public string? SpecialtyName { get; set; }
        public decimal? SurgeryAmount { get; set; }
        public string? Grade_LevelId { get; set; }
        public string? Grade_Level { get; set; }
        public string? SurgeryDate { get; set; }






    }



    public class OTbillTemplatedetaillistDTO
    {
        public long OTBTempId { get; set; }
        public long OTBTempDetId { get; set; }
        public long ServiceId { get; set; }
        public string? ServiceName { get; set; }
        public string? CreatedByName { get; set; }
        public string? UpdatedByName { get; set; }
        public double Percentage { get; set; }
        public int SequenceNo { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedDateTime { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDateTime { get; set; }
    }

    public class WorkflowInfolistDto
    {
        public long PatientWorkflowActionId { get; set; }
        public long Opipid { get; set; }
        public long Opiptype { get; set; }
        public int UnitId { get; set; }
        public long WorkflowId { get; set; }
        public string WorkFlowName { get; set; }
        public string WFUrl { get; set; }
        public string WFMode { get; set; }
        public string ActionStatus { get; set; }
        public string Remarks { get; set; }
       public int? CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string CreatedByName { get; set; }
        public string ModifiedByName { get; set; }
    }
}

