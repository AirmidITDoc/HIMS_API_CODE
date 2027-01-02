using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class MMessageEventMapping
    {
        public int MappingId { get; set; }
        public int EventId { get; set; }
        public string MessageType { get; set; } = null!;
        public bool? IsActive { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
