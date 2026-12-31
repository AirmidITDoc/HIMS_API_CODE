using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentAiWorkerHeartbeat
    {
        public string WorkerId { get; set; } = null!;
        public DateTime HeartbeatDate { get; set; }
        public string Status { get; set; } = null!;
        public bool OllamaReachable { get; set; }
        public string? CapabilitiesJson { get; set; }
        public string ConfigurationVersion { get; set; } = null!;
    }
}
