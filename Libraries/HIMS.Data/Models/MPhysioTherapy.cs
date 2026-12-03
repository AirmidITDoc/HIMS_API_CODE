using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class MPhysioTherapy
    {
        public MPhysioTherapy()
        {
            MPhysioProcedures = new HashSet<MPhysioProcedure>();
        }

        public long TherapyId { get; set; }
        public string TherapyCode { get; set; } = null!;
        public string TherapyName { get; set; } = null!;
        public string? TherapyDescription { get; set; }
        public bool? IsActive { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }

        public virtual ICollection<MPhysioProcedure> MPhysioProcedures { get; set; }
    }
}
