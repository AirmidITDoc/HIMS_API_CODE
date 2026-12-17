using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TDoctorPhoneAppointmentSlot
    {
        public long PhoneAppSlotId { get; set; }
        public int DoctorId { get; set; }
        public int UnitId { get; set; }
        public DateTime PhoneAppointmentDate { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string SlotStatus { get; set; } = null!;
        public string? SessionType { get; set; }
        public long? AppointmentId { get; set; }
        public string Mode { get; set; } = null!;
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool? IsCancelled { get; set; }
        public long? IsCancelledBy { get; set; }
        public DateTime? IsCancelledDate { get; set; }
    }
}
