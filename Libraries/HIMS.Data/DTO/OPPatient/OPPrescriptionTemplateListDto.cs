using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.OPPatient
{
    public class OPPrescriptionTemplateListDto
    {
        public long OpprescriptionTemplateId { get; set; }
        public long Opipid { get; set; }
        public int Opiptype { get; set; }
        public string PresTemplateDescription { get; set; } = null!;
        public string PresShortName { get; set; } = null!;
        public long VisitingDocId { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public long? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public string? VisitingDocName { get; set; }
        public string? CreatedByName { get; set; }
        public long PresTemplateId { get; set; }

    }
}
