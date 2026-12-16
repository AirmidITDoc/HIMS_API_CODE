using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class TOtCheckList
    {
        public long OtcheckListId { get; set; }
        public long Opipid { get; set; }
        public byte Opiptype { get; set; }
        public long CheckListDescriptionId { get; set; }
        public string CheckListDescription { get; set; } = null!;
        public bool Status { get; set; }
        public string? Remark { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }


    public partial class TOtCheckListDto
    {
        public long OTCheckListId { get; set; }
        public string? Name { get; set; }
        public long ConstantId { get; set; }
        public bool Value { get; set; }
        public string? ConstantType { get; set; }
        public string? Remark { get; set; } 
       
    }
}
