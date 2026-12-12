using HIMS.API.Models.Masters;
using HIMS.Data.Models;

namespace HIMS.API.Models.Pathology
{
    public class HomeCollectionTrackingModel
    {
        public long HctrackingId { get; set; }
        public string? HctrackingNo { get; set; }
        public long Hcid { get; set; }
        public long PatientId { get; set; }
        public long StatusId { get; set; }
        public string Status { get; set; } = null!;
        public DateTime TranDatetime { get; set; }
    }
}