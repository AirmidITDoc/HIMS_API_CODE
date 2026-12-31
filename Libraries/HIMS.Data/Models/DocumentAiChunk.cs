using System;
using System.Collections.Generic;

namespace HIMS.Data.Models
{
    public partial class DocumentAiChunk
    {
        public long Id { get; set; }
        public long JobId { get; set; }
        public long? DocumentId { get; set; }
        public int PageNumber { get; set; }
        public int ChunkIndex { get; set; }
        public string Text { get; set; } = null!;
        public string EmbeddingJson { get; set; } = null!;
        public int EmbeddingDimensions { get; set; }
        public string EmbeddingModel { get; set; } = null!;
        public string Citation { get; set; } = null!;
        public DateTime CreatedDate { get; set; }

        public virtual DocumentAiJob Job { get; set; } = null!;
    }
}
