using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TPatientWorkflowAction
    {
        public long PatientWorkflowActionId { get; set; }
        public long? Opipid { get; set; }
        public long? Opiptype { get; set; }
        public int UnitId { get; set; }
        public int WorkflowId { get; set; }
        public string ActionStatus { get; set; } = null!;
        public string? Remarks { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
