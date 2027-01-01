using System.Net.Http.Json;
using System.Text.Json.Nodes;
using HIMS.API.Infrastructure;

namespace HIMS.API.Utility
{
    public interface IDocumentIntelligenceOllamaClient
    {
        Task<IReadOnlyList<float>> EmbedAsync(string text, CancellationToken cancellationToken);
        Task<string> AnswerAsync(
            string question, string evidence, CancellationToken cancellationToken);
        Task<bool> IsHealthyAsync(CancellationToken cancellationToken);
    }

    public sealed class DocumentIntelligenceOllamaClient : IDocumentIntelligenceOllamaClient
    {
        private readonly HIMS.Data.Models.HIMSDbContext _db;
        private readonly HttpClient _httpClient;
        private readonly DocumentIntelligenceConfigurationState _configuration;

        public DocumentIntelligenceOllamaClient(
            HttpClient httpClient, DocumentIntelligenceConfigurationState configuration, HIMS.Data.Models.HIMSDbContext db)
        {
            _db = db;
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public async Task<IReadOnlyList<float>> EmbedAsync(
            string text, CancellationToken cancellationToken)
        {
            using var response = await _httpClient.PostAsJsonAsync("api/embed", new
            {
                model = _configuration.Options.Models.Embedding,
                input = text
            }, cancellationToken);
            response.EnsureSuccessStatusCode();
            var root = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            var values = root?["embeddings"]?[0]?.AsArray()
                ?? throw new InvalidDataException("OLLAMA_EMBEDDING_MALFORMED");
            return values.Select(value => value?.GetValue<float>() ?? 0).ToArray();
        }

        public async Task<string> AnswerAsync(
            string question, string evidence, CancellationToken cancellationToken)
        {
            var choice = HIMS.Data.AiModelSettings.Read(_db, _configuration.Options.DefaultEnabled).Documents;
            using var response = await choice.SendAsync(_httpClient, new
            {
                model = choice.Selected(_configuration.Options.Models.Extraction),
                stream = false,
                messages = new object[]
                {
                    new
                    {
                        role = "system",
                        content = "Answer only from the supplied evidence. If evidence is insufficient, say 'No evidence'. Include the citation token exactly for every fact."
                    },
                    new
                    {
                        role = "user",
                        content = $"Question: {question}\nEvidence:\n{evidence}"
                    }
                }
            }, cancellationToken);
            response.EnsureSuccessStatusCode();
            var root = JsonNode.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
            return root?["message"]?["content"]?.GetValue<string>()
                ?? root?["response"]?.GetValue<string>()
                ?? "No evidence";
        }

        public async Task<bool> IsHealthyAsync(CancellationToken cancellationToken)
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeout.CancelAfter(
                TimeSpan.FromSeconds(_configuration.Options.Worker.HealthTimeoutSeconds));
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
    }
}
