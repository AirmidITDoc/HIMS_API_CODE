using HIMS.Data;
using HIMS.Data.Models;
using HIMS.API.Utility;
using HIMS.Core.Domain.AIAssistant;
using HIMS.Services.AIAssistant;
using HIMS.Services.Dashboard;
using HIMS.Services.Pharmacy;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Net;
using Xunit;

namespace HIMS.DocumentIntelligence.Tests;

public class AiModelSettingsTests
{
    [Fact]
    public async Task Choices_persist_independently_and_disable_chat()
    {
        using var db = new HIMSDbContext(new DbContextOptionsBuilder<HIMSDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options);
        var defaults = AiModelSettings.Read(db, false);
        Assert.Equal("disabled", defaults.Documents.Mode);
        Assert.Equal("builtin", defaults.Chat.Mode);
        var settings = new AiModelSettings(new("offline", "vision:v1", "hosted"), new("disabled", "", ""));
        await settings.SaveAsync(db);
        db.ChangeTracker.Clear();
        Assert.Equal(settings, AiModelSettings.Read(db));

        var service = new AiAssistantService(Mock.Of<IDashboardService>(), Mock.Of<IPharmacyReorderService>(),
            new AiChatModel(new HttpClient(), db));
        Assert.False((await service.GetCapabilitiesAsync(1, 1, 1, "request")).Data!.Enabled);
        Assert.Null((await service.ChatAsync(new AiAssistantChatInput { UserId = 1 })).Data);

        var online = settings with { Documents = settings.Documents with { Mode = "online" } };
        await online.SaveAsync(db);
        Assert.Equal("disabled", AiModelSettings.Read(db, false, DateTime.MinValue).Documents.Mode);
        Assert.Equal("online", AiModelSettings.Read(db, false, DateTime.MaxValue).Documents.Mode);
        await defaults.SaveAsync(db);
        Assert.Equal(defaults, AiModelSettings.Read(db));
    }

    [Fact]
    public void Invalid_modes_and_missing_models_are_rejected()
    {
        Assert.False(new AiModelChoice("builtin", "", "").Valid(false));
        Assert.False(new AiModelChoice("offline", "model:cloud", "").Valid(true));
        Assert.False(new AiModelChoice("offline", "", "").Valid(true));
        Assert.False(new AiModelChoice("online", "", "").Valid(false));
        Assert.True(new AiModelChoice("online", "", "vision:v2").Valid(false));
    }

    [Fact]
    public async Task Online_uses_only_hosted_endpoint_and_offline_never_sends_key()
    {
        var url = Environment.GetEnvironmentVariable("HIMS_AI_ONLINE_URL");
        var key = Environment.GetEnvironmentVariable("HIMS_AI_ONLINE_KEY");
        try
        {
            Environment.SetEnvironmentVariable("HIMS_AI_ONLINE_URL", "https://provider.invalid/");
            Environment.SetEnvironmentVariable("HIMS_AI_ONLINE_KEY", "test-key");
            var handler = new RecordingHandler();
            using var http = new HttpClient(handler) { BaseAddress = new Uri("http://localhost:11434/") };
            foreach (var mode in new[] { "online", "offline" })
            {
                var choice = new AiModelChoice(mode, "local", "hosted");
                using var response = await choice.SendAsync(http, new { model = choice.Selected("") }, default);
            }
            Assert.Equal("https://provider.invalid/api/chat Bearer test-key", handler.Calls[0]);
            Assert.Equal("http://localhost:11434/api/chat ", handler.Calls[1]);
        }
        finally
        {
            Environment.SetEnvironmentVariable("HIMS_AI_ONLINE_URL", url);
            Environment.SetEnvironmentVariable("HIMS_AI_ONLINE_KEY", key);
        }
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public List<string> Calls { get; } = new();
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
        {
            Calls.Add($"{request.RequestUri} {request.Headers.Authorization}");
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
