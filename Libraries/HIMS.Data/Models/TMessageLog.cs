using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TMessageLog
    {
        public long MessageLogId { get; set; }
        public string? MessageType { get; set; }
        public long? TranId { get; set; }
        public string? Channel { get; set; }
        public bool? IsSent { get; set; }
        public long? SmsoutGoingId { get; set; }
        public DateTime? Smsdate { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime? CreatedDate { get; set; }
    }
}
