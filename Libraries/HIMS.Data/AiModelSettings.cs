using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.RegularExpressions;

namespace HIMS.Data;

public sealed record AiModelChoice(string Mode, string OfflineModel, string OnlineModel)
{
    public string Selected(string fallback) => Mode == "online" ? OnlineModel :
        string.IsNullOrEmpty(OfflineModel) ? fallback : OfflineModel;

    public bool Valid(bool chat)
    {
        static bool Name(string? value) => value != null &&
            Regex.IsMatch(value, @"\A[a-zA-Z0-9][a-zA-Z0-9_./:-]{0,79}\z");
        return (Mode is "disabled" or "offline" or "online" || chat && Mode == "builtin")
            && (OfflineModel == "" || Name(OfflineModel) &&
                !OfflineModel.Contains("cloud", StringComparison.OrdinalIgnoreCase))
            && (OnlineModel == "" || Name(OnlineModel))
            && (Mode != "offline" || !chat || OfflineModel != "")
            && (Mode != "online" || OnlineModel != "");
    }

    public static bool OnlineReady => OnlineUri() != null && !string.IsNullOrWhiteSpace(OnlineKey);
    private static string? OnlineKey => Environment.GetEnvironmentVariable("HIMS_AI_ONLINE_KEY");
    private static Uri? OnlineUri() =>
        Uri.TryCreate(Environment.GetEnvironmentVariable("HIMS_AI_ONLINE_URL"), UriKind.Absolute, out var uri)
        && uri.Scheme == "https" && uri.UserInfo == "" && uri.Query == "" && uri.Fragment == ""
        ? new Uri(uri.AbsoluteUri.TrimEnd('/') + "/api/chat") : null;

    public async Task<HttpResponseMessage> SendAsync(HttpClient client, object payload, CancellationToken token)
    {
        if (Mode == "offline") return await client.PostAsJsonAsync("api/chat", payload, token);
        if (Mode != "online" || !OnlineReady) throw new InvalidOperationException("AI_PROVIDER_UNAVAILABLE");
        using var request = new HttpRequestMessage(HttpMethod.Post, OnlineUri())
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", OnlineKey);
        return await client.SendAsync(request, token);
    }
}

public sealed record AiModelSettings(AiModelChoice Documents, AiModelChoice Chat)
{
    private const string Prefix = "HimsAI.";
    public static AiModelSettings Read(HIMSDbContext db, bool documentsEnabled = true, DateTime? uploadedAt = null)
    {
        var values = db.AppSettings.AsNoTracking().Where(x => x.SettingKey.StartsWith(Prefix))
            .ToDictionary(x => x.SettingKey, x => x.SettingValue);
        AiModelChoice Get(string feature, string initial)
        {
            string Value(string key, string fallback = "") =>
                values.GetValueOrDefault(Prefix + feature + "." + key, fallback);
            var choice = new AiModelChoice(Value("Mode", initial), Value("Offline"), Value("Online"));
            return choice.Valid(feature == "Chat") ? choice : new("disabled", "", "");
        }
        var documents = Get("Documents", documentsEnabled ? "offline" : "disabled");
        // Batch processing runs in a separate scope and may start after the provider changed.
        if (documents.Mode == "online" && uploadedAt.HasValue &&
            (!long.TryParse(values.GetValueOrDefault(Prefix + "Documents.OnlineSince"), out var since)
             || uploadedAt.Value.Ticks <= since))
            documents = documents with { Mode = "disabled" };
        return new(documents, Get("Chat", "builtin"));
    }

    public async Task SaveAsync(HIMSDbContext db)
    {
        var rows = await db.AppSettings.Where(x => x.SettingKey.StartsWith(Prefix))
            .ToDictionaryAsync(x => x.SettingKey);
        void Set(string key, string value)
        {
            key = Prefix + key;
            if (rows.TryGetValue(key, out var row)) row.SettingValue = value;
            else db.AppSettings.Add(new AppSetting { SettingKey = key, SettingValue = value });
        }
        void Save(string feature, AiModelChoice choice)
        {
            Set(feature + ".Mode", choice.Mode);
            Set(feature + ".Offline", choice.OfflineModel);
            Set(feature + ".Online", choice.OnlineModel);
        }
        if (Documents.Mode == "online" &&
            (!rows.TryGetValue(Prefix + "Documents.Mode", out var previous) || previous.SettingValue != "online"))
            Set("Documents.OnlineSince", HIMS.Core.Infrastructure.AppTime.Now.Ticks.ToString());
        Save("Documents", Documents);
        Save("Chat", Chat);
        await db.SaveChangesAsync();
    }
}
