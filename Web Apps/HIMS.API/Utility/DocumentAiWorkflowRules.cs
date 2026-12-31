using HIMS.Data.Models;

namespace HIMS.API.Utility
{
    public static class DocumentAiWorkflowRules
    {
        public static bool ShouldQueueIdentitySuggestion(
            DocumentProcessingBatch batch, DocumentProcessingItem item)
        {
            if (!string.Equals(batch.IdentificationMode, "AiSuggest",
                    StringComparison.OrdinalIgnoreCase) ||
                item.Status is not ("ReviewRequired" or "Failed"))
                return false;
            var message = item.ErrorMessage ?? string.Empty;
            return message.Contains("No QR code or barcode",
                       StringComparison.OrdinalIgnoreCase) ||
                   (message.Contains("was not found", StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(item.DocumentTrackingId)) ||
                   message.Contains("not a valid application tracking",
                       StringComparison.OrdinalIgnoreCase);
        }
    }
}
