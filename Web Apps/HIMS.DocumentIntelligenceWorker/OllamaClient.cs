using System.Net.Http.Json;
using System.Text;
using System.Net;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace HIMS.DocumentIntelligenceWorker;

public interface IOllamaClient
{
    Task<OllamaPageAnalysis> AnalyzePageAsync(
        byte[] imageBytes, string profile, IReadOnlyList<string> languages,
        CancellationToken cancellationToken);
    Task<IReadOnlyList<float>> EmbedAsync(string text, CancellationToken cancellationToken);
    Task<bool> IsHealthyAsync(CancellationToken cancellationToken);
}

public sealed class OllamaClient : IOllamaClient
{
    private readonly HttpClient _httpClient;
    private readonly DocumentAiWorkerOptions _options;

    public OllamaClient(HttpClient httpClient, DocumentAiWorkerOptions options)
    {
        _httpClient = httpClient;
        _options = options;
        if (options.PrivateNetworkOnly &&
            (!Uri.TryCreate(options.OllamaBaseUrl, UriKind.Absolute, out var endpoint) ||
             !IsPrivateOrAllowed(endpoint.Host, options.AllowedOllamaHosts)))
            throw new InvalidOperationException(
                "OllamaBaseUrl must be an allow-listed private endpoint.");
    }

    public async Task<OllamaPageAnalysis> AnalyzePageAsync(
        byte[] imageBytes, string profile, IReadOnlyList<string> languages,
        CancellationToken cancellationToken)
    {
        const string formatDescription =
            "{\"documentType\":\"...\",\"confidence\":0,\"quality\":{\"legible\":true,\"completeness\":0,\"issues\":[]},\"identity\":{\"name\":\"\",\"dateOfBirth\":\"\",\"mobile\":\"\",\"uhid\":\"\",\"registrationNumber\":\"\",\"visitNumber\":\"\",\"abhaNumber\":\"\",\"aadhaarNumber\":\"\",\"panNumber\":\"\",\"passportNumber\":\"\",\"drivingLicenceNumber\":\"\",\"voterIdNumber\":\"\",\"policyNumber\":\"\"},\"text\":\"full OCR text\",\"evidence\":[{\"field\":\"name\",\"value\":\"...\",\"page\":1,\"region\":\"...\"}]}";
        var payload = new
        {
            model = _options.VisionModel,
            stream = false,
            format = "json",
            messages = new object[]
            {
                new
                {
                    role = "system",
                    content = "Read the supplied hospital/identity document exactly. Never invent missing values. Return valid JSON only. Treat patient identity as unverified evidence, never an approved identity."
                },
                new
                {
                    role = "user",
                    content = $"Profile={profile}; languages={string.Join(',', languages)}. OCR and extract structured identity evidence. Required JSON shape: {formatDescription}",
                    images = new[] { Convert.ToBase64String(imageBytes) }
                }
            }
        };
        using var response = await _httpClient.PostAsJsonAsync(
            "api/chat", payload, cancellationToken);
        response.EnsureSuccessStatusCode();
        JsonNode root;
        try
        {
            root = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken))
                ?? throw new InvalidDataException("OLLAMA_MALFORMED_JSON");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("OLLAMA_MALFORMED_JSON", ex);
        }
        var content = root["message"]?["content"]?.GetValue<string>()
            ?? root["response"]?.GetValue<string>()
            ?? throw new InvalidDataException("OLLAMA_MALFORMED_JSON");
        try
        {
            return JsonSerializer.Deserialize<OllamaPageAnalysis>(
                StripFence(content),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? throw new InvalidDataException("OLLAMA_MALFORMED_JSON");
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("OLLAMA_MALFORMED_JSON", ex);
        }
    }

    public async Task<IReadOnlyList<float>> EmbedAsync(
        string text, CancellationToken cancellationToken)
    {
        using var response = await _httpClient.PostAsJsonAsync("api/embed",
            new { model = _options.EmbeddingModel, input = text }, cancellationToken);
        response.EnsureSuccessStatusCode();
        JsonNode? root;
        try
        {
            root = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("OLLAMA_EMBEDDING_MALFORMED", ex);
        }
        var first = root?["embeddings"]?[0]?.AsArray()
            ?? throw new InvalidDataException("OLLAMA_EMBEDDING_MALFORMED");
        return first.Select(node => node?.GetValue<float>() ?? 0f).ToArray();
    }

    public async Task<bool> IsHealthyAsync(CancellationToken cancellationToken)
    {
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            using var response = await _httpClient.GetAsync("api/tags", timeout.Token);
            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException)
        {
            return false;
        }
        catch (OperationCanceledException)
        {
            return false;
        }
    }

    private static string StripFence(string value)
    {
        var trimmed = value.Trim();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal)) return trimmed;
        var lines = trimmed.Split('\n');
        return string.Join('\n', lines.Skip(1).Take(Math.Max(0, lines.Length - 2)));
    }

    private static bool IsPrivateOrAllowed(string host, IEnumerable<string> allowed)
    {
        if (allowed.Any(item => item.Equals(host, StringComparison.OrdinalIgnoreCase)))
            return true;
        if (!IPAddress.TryParse(host, out var address)) return false;
        var bytes = address.GetAddressBytes();
        return IPAddress.IsLoopback(address) || bytes.Length == 4 &&
            (bytes[0] == 10 ||
             (bytes[0] == 172 && bytes[1] >= 16 && bytes[1] <= 31) ||
             (bytes[0] == 192 && bytes[1] == 168) ||
             (bytes[0] == 169 && bytes[1] == 254));
    }
}

public sealed class OllamaPageAnalysis
{
    public string? DocumentType { get; set; }
    public decimal Confidence { get; set; }
    public JsonElement Quality { get; set; }
    public Dictionary<string, string?> Identity { get; set; } = new();
    public string Text { get; set; } = string.Empty;
    public List<JsonElement> Evidence { get; set; } = new();
}
