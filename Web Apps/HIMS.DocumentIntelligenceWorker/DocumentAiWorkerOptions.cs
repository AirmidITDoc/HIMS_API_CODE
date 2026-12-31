namespace HIMS.DocumentIntelligenceWorker;

public sealed class DocumentAiWorkerOptions
{
    public const string SectionName = "DocumentAiWorker";
    public string WorkerId { get; set; } = Environment.MachineName + "-document-ai";
    public string QueueName { get; set; } = "document-ai";
    public string OllamaBaseUrl { get; set; } = "http://127.0.0.1:11434";
    public HIMS.Data.AiModelChoice Choice { get; set; } = new("offline", "", "");
    public string VisionModel { get; set; } = "llava";
    public string ExtractionModel { get; set; } = "llava";
    public string EmbeddingModel { get; set; } = "nomic-embed-text";
    public string ConfigurationVersion { get; set; } = "ai-review-1";
    public int PollSeconds { get; set; } = 3;
    public int LeaseSeconds { get; set; } = 120;
    public int MaxAttempts { get; set; } = 3;
    public int RequestTimeoutSeconds { get; set; } = 90;
    public int MaxPages { get; set; } = 200;
    public int ImageDpi { get; set; } = 180;
    public bool PrivateNetworkOnly { get; set; } = true;
    public List<string> AllowedOllamaHosts { get; set; } = new() { "localhost", "127.0.0.1" };
    public List<string> SupportedLanguages { get; set; } = new() { "en", "hi", "mr" };
    public int MinimumRequiredIdentityFields { get; set; } = 2;
    public bool RequireNameWithDobOrIdentifier { get; set; } = true;
}
