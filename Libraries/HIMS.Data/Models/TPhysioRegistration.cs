using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPhysioRegistration
    {
        public TPhysioRegistration()
        {
            TPhysioAssessments = new HashSet<TPhysioAssessment>();
            TPhysioTreatmentPlans = new HashSet<TPhysioTreatmentPlan>();
            TPhysioTreatmentSessions = new HashSet<TPhysioTreatmentSession>();
        }

        public long PhysioId { get; set; }
        public DateTime PhysioRegDate { get; set; }
        public DateTime PhysioRegTime { get; set; }
        public long UnitId { get; set; }
        public string PhysioNo { get; set; } = null!;
        public long? Opipid { get; set; }
        public string? Opiptype { get; set; }
        public long? AppointmentId { get; set; }
        public long? BillId { get; set; }
        public string RegistrationType { get; set; } = null!;
        public long? ReferredDoctorId { get; set; }
        public long? AssignedTherapistId { get; set; }
        public string Priority { get; set; } = null!;
        public string RegistrationStatus { get; set; } = null!;
        public string? Remarks { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual ICollection<TPhysioAssessment> TPhysioAssessments { get; set; }
        public virtual ICollection<TPhysioTreatmentPlan> TPhysioTreatmentPlans { get; set; }
        public virtual ICollection<TPhysioTreatmentSession> TPhysioTreatmentSessions { get; set; }
    }
}
