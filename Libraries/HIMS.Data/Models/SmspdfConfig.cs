using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class SmspdfConfig
    {
        public long Smsid { get; set; }
        public string Section { get; set; } = null!;
        public string Type { get; set; } = null!;
        public string PdfModeName { get; set; } = null!;
        public string FieldName { get; set; } = null!;
        public bool PasswordProtectedPdf { get; set; }
        public string TemplateName { get; set; } = null!;
        public bool IsWhatsApp { get; set; }
        public bool IsEmail { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
