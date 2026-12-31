using HIMS.Data;
using HIMS.Data.Models;
using HIMS.Services.AIAssistant;
using System.Text.Json.Nodes;

namespace HIMS.API.Utility;

public sealed class AiChatModel : IAiChatModel
{
    private readonly HttpClient _client;
    private readonly AiModelChoice _choice;
    public string Mode => _choice.Mode;

    public AiChatModel(HttpClient client, HIMSDbContext db)
    {
        _client = client;
        _choice = AiModelSettings.Read(db).Chat;
    }

    public async Task<string?> AnswerAsync(string message, string language)
    {
        try
        {
            using var response = await _choice.SendAsync(_client, new
            {
                model = _choice.Selected(""),
                stream = false,
                messages = new[]
                {
                    new { role = "system", content = $"Answer general HIMS workflow questions in {language}. You cannot access records, report live totals, provide clinical advice or perform actions. Do not invent data or menu links." },
                    new { role = "user", content = message }
                }
            }, CancellationToken.None);
            response.EnsureSuccessStatusCode();
            var root = JsonNode.Parse(await response.Content.ReadAsStringAsync());
            return root?["message"]?["content"]?.GetValue<string>();
        }
        catch (Exception ex) when (ex is HttpRequestException or OperationCanceledException
            or InvalidOperationException or System.Text.Json.JsonException or FormatException)
        {
            return null;
        }
    }
}
