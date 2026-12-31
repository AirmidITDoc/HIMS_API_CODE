using System.Text.Json;
using HIMS.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace HIMS.DocumentIntelligenceWorker;

public sealed class DocumentAiWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly DocumentAiWorkerOptions _options;
    private readonly ILogger<DocumentAiWorker> _logger;

    public DocumentAiWorker(
        IServiceScopeFactory scopeFactory,
        Microsoft.Extensions.Options.IOptions<DocumentAiWorkerOptions> options,
        ILogger<DocumentAiWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        DateTime nextHeartbeat = DateTime.MinValue;
        while (!stoppingToken.IsCancellationRequested)
        {
            var worked = false;
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var processor = scope.ServiceProvider.GetRequiredService<DocumentAiJobProcessor>();
                var job = await processor.LeaseAsync(stoppingToken);
                if (job != null)
                {
                    worked = true;
                    await processor.ProcessAsync(job, stoppingToken);
                }
                if (DateTime.UtcNow >= nextHeartbeat)
                {
                    await UpdateHeartbeatAsync(scope, stoppingToken);
                    nextHeartbeat = DateTime.UtcNow.AddSeconds(15);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Document AI worker iteration failed without exposing patient data.");
            }

            if (!worked)
                await Task.Delay(
                    TimeSpan.FromSeconds(Math.Max(1, _options.PollSeconds)),
                    stoppingToken);
        }
    }

    private async Task UpdateHeartbeatAsync(IServiceScope scope, CancellationToken cancellationToken)
    {
        var current = scope.ServiceProvider.GetRequiredService<DocumentAiWorkerOptions>();
        var reachable = current.Choice.Mode != "disabled" &&
            (current.Choice.Mode != "online" || HIMS.Data.AiModelChoice.OnlineReady) &&
            await scope.ServiceProvider.GetRequiredService<IOllamaClient>().IsHealthyAsync(cancellationToken);
        var context = scope.ServiceProvider.GetRequiredService<HIMSDbContext>();
        var heartbeat = await context.DocumentAiWorkerHeartbeats
            .FirstOrDefaultAsync(item => item.WorkerId == _options.WorkerId, cancellationToken);
        if (heartbeat == null)
        {
            heartbeat = new DocumentAiWorkerHeartbeat { WorkerId = _options.WorkerId };
            context.DocumentAiWorkerHeartbeats.Add(heartbeat);
        }
        heartbeat.HeartbeatDate = DateTime.UtcNow;
        heartbeat.Status = reachable ? "Healthy" : "OllamaUnavailable";
        heartbeat.OllamaReachable = reachable;
        heartbeat.ConfigurationVersion = _options.ConfigurationVersion;
        heartbeat.CapabilitiesJson = JsonSerializer.Serialize(new
        {
            ocr = true,
            classification = true,
            extraction = true,
            embeddings = true,
            model = current.VisionModel,
            embeddingModel = _options.EmbeddingModel,
            languages = _options.SupportedLanguages
        });
        await context.SaveChangesAsync(cancellationToken);
    }
}
