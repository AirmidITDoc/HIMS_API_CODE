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

    public partial class DocumentAiJob
    {
        [NotMapped]
        public ICollection<DocumentAiCandidate> Candidates
        {
            get => DocumentAiCandidates;
            set => DocumentAiCandidates = value;
        }

        [NotMapped]
        public ICollection<DocumentAiChunk> Chunks
        {
            get => DocumentAiChunks;
            set => DocumentAiChunks = value;
        }

        [NotMapped]
        public ICollection<DocumentAiPageResult> PageResults
        {
            get => DocumentAiPageResults;
            set => DocumentAiPageResults = value;
        }
    }
}
