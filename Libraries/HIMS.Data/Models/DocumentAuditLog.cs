using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentAuditLog
    {
        public long Id { get; set; }
        public long? DocumentId { get; set; }
        public long? AdmissionId { get; set; }
        public long? CategoryId { get; set; }
        public long? PatientId { get; set; }
        public string? RegistrationNo { get; set; }
        public string? VisitNo { get; set; }
        public string Action { get; set; } = null!;
        public string? FileName { get; set; }
        public string? Details { get; set; }
        public long ActionById { get; set; }
        public string? ActionByName { get; set; }
        public DateTime ActionDate { get; set; }
    }
}
