using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentAiCandidate
    {
        public long Id { get; set; }
        public long JobId { get; set; }
        public int Rank { get; set; }
        public long? PatientId { get; set; }
        public long? AdmissionId { get; set; }
        public string? PatientName { get; set; }
        public string? RegistrationNo { get; set; }
        public decimal Score { get; set; }
        public string EvidenceJson { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime CreatedDate { get; set; }

        public virtual DocumentAiJob Job { get; set; } = null!;
    }
}
