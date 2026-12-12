using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class THomeCollectionTracking
    {
        public long HctrackingId { get; set; }
        public string? HctrackingNo { get; set; }
        public long Hcid { get; set; }
        public long PatientId { get; set; }
        public long StatusId { get; set; }
        public string Status { get; set; } = null!;
        public DateTime TranDatetime { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public virtual THomeCollectionRegistrationInfo? HomeCollection { get; set; }
    }
}
