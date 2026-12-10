using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentRecentPatient
    {
        public int UserId { get; set; }
        public long PatientId { get; set; }
        public DateTime SelectedAt { get; set; }
    }
}
