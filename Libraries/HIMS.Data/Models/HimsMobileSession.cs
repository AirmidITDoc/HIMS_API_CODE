using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class HimsMobileSession
    {
        public string SessionId { get; set; } = null!;
        public long UserId { get; set; }
        public string DeviceId { get; set; } = null!;
        public byte[] RefreshTokenHash { get; set; } = null!;
        public DateTime ExpiresAtUtc { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime LastUsedAtUtc { get; set; }
        public DateTime? RevokedAtUtc { get; set; }
    }
}
