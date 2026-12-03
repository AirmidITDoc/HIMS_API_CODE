using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class MPhysioProcedure
    {
        public long ProcedureId { get; set; }
        public long TherapyId { get; set; }
        public string ProcedureCode { get; set; } = null!;
        public string ProcedureName { get; set; } = null!;
        public int DefaultDuration { get; set; }
        public string? Description { get; set; }
        public bool? IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual MPhysioTherapy Therapy { get; set; } = null!;
    }
}
