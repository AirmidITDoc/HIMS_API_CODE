using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TOtPostOpnote
    {
        public long OtpostNotesId { get; set; }
        public long OtbookingId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public string? Otprocedure { get; set; }
        public string? Findings { get; set; }
        public string? Diagnosis { get; set; }
        public string? Complications { get; set; }
        public string? Drain { get; set; }
        public string? Dressing { get; set; }
        public string? Instructions { get; set; }
        public long Createdby { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
    }
}
