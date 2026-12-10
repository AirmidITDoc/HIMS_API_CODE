namespace HIMS.API.Models.DocumentManagement
{
    public class DocumentCategoryEditModel
    {
        private string? _icon;
        private int? _sortOrder;
        private string? _color;
        public long Id { get; set; }
        public string? DocCategory { get; set; }
        public string? Icon { get => _icon; set { _icon = value; IconSpecified = true; } }
        public string? Color { get => _color; set { _color = value; ColorSpecified = true; } }
        public int? SortOrder { get => _sortOrder; set { _sortOrder = value; SortOrderSpecified = true; } }
        [System.Text.Json.Serialization.JsonIgnore] public bool IconSpecified { get; private set; }
        [System.Text.Json.Serialization.JsonIgnore] public bool ColorSpecified { get; private set; }
        [System.Text.Json.Serialization.JsonIgnore] public bool SortOrderSpecified { get; private set; }
    }

    public class DocumentCategoryModel
    {
        public long Id { get; set; }
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public long? ParentId { get; set; }
        public string DocCategory { get; set; } = null!;
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public string? Icon { get; set; }
        public string? Color { get; set; }
        [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.Never)]
        public int? SortOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }
}
