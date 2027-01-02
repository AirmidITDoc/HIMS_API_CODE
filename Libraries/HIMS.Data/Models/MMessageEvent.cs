using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class MMessageEvent
    {
        public int EventId { get; set; }
        public string EventCode { get; set; } = null!;
        public string EventName { get; set; } = null!;
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
