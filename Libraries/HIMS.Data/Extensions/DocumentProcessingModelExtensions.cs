using System.ComponentModel.DataAnnotations.Schema;

namespace HIMS.Data.Models
{
    public partial class DocumentProcessingBatch
    {
        [NotMapped]
        public ICollection<DocumentProcessingItem> Items
        {
            get => DocumentProcessingItems;
            set => DocumentProcessingItems = value;
        }
    }

    public partial class DocumentProcessingItem
    {
        [NotMapped]
        public int? DetectionRotationAngle { get; set; }

        [NotMapped]
        public string? DetectionPreprocessingMethod { get; set; }

        [NotMapped]
        public int? DetectionAttempts { get; set; }
    }
}
