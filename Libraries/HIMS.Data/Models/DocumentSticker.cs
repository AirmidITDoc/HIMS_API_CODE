using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentSticker
    {
        public long Id { get; set; }
        public string DocumentTrackingId { get; set; } = null!;
        public long PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public string Uhid { get; set; } = null!;
        public string RegistrationNo { get; set; } = null!;
        public long AdmissionId { get; set; }
        public string VisitNo { get; set; } = null!;
        public long CategoryId { get; set; }
        public string Category { get; set; } = null!;
        public string Payload { get; set; } = null!;
        public int GeneratedById { get; set; }
        public string GeneratedByName { get; set; } = null!;
        public DateTime GeneratedDate { get; set; }
    }
}
