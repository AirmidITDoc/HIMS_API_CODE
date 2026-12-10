using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIMS.Data.DTO.DocumentManagement
{
    public class DocumentCategoryDto
    {
        public long Id { get; set; }

        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public long? ParentId { get; set; }

        public string DocCategory { get; set; }

        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public string? Icon { get; set; }
        public string? Color { get; set; }

        public int DocumentCount { get; set; }
        public bool HasChildren { get; set; }
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public int? SortOrder { get; set; }

        public List<DocumentCategoryDto> Children { get; set; } = new();
    }
}
