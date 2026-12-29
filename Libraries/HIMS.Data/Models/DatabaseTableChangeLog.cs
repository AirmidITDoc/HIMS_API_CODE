using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DatabaseTableChangeLog
    {
        public long Id { get; set; }
        public string? EventType { get; set; }
        public string? SchemaName { get; set; }
        public string? TableName { get; set; }
        public string? LoginName { get; set; }
        public string? HostName { get; set; }
        public DateTime? ChangeDate { get; set; }
        public string? Sqlcommand { get; set; }
        public string? EventDetails { get; set; }
    }
}
