using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OPPatient.PhysioTherapy
{
    public class PhysioRegistrationListDto
    {
        public long PhysioId { get; set; }
        public DateTime PhysioRegDate { get; set; }
        public DateTime PhysioRegTime { get; set; }
        public long UnitId { get; set; }
        public string PhysioNo { get; set; } = null!;
        public long? Opipid { get; set; }
        public string? RegNo { get; set; }
        public string? PatientName { get; set; }
        public byte? Opiptype { get; set; }
        public long? AppointmentId { get; set; }
        public long? BillId { get; set; }
        public string RegistrationType { get; set; } = null!;
        public long? ReferredDoctorId { get; set; }
        public long? AssignedTherapistId { get; set; }
        public string? ReferredDoctorName { get; set; }
        public string? AssignedTherapistName { get; set; }
        public string Priority { get; set; } = null!;
        public string RegistrationStatus { get; set; } = null!;
        public string? Remarks { get; set; }
    }
    public class PhysioAutoCompleteDto
    {
        public long PhysioId { get; set; }
        public long? OPIPID { get; set; }
        public byte? OPIPType { get; set; }
        public string PatientName { get; set; } = null!;
        public long? AppointmentId { get; set; }
        public string PhysioNo { get; set; } = null!;
    }
}
