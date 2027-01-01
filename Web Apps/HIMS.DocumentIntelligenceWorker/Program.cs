using HIMS.Data;
using HIMS.Data.Models;
using HIMS.DocumentIntelligenceWorker;
using Microsoft.EntityFrameworkCore;

await Host.CreateDefaultBuilder(args)
    .UseWindowsService(options => options.ServiceName = "HIMS Document Intelligence Worker")
    .ConfigureServices((host, services) =>
    {
        var section = host.Configuration.GetSection(DocumentAiWorkerOptions.SectionName);
        var options = section.Get<DocumentAiWorkerOptions>() ?? new DocumentAiWorkerOptions();
        services.Configure<DocumentAiWorkerOptions>(section);
        services.AddScoped(provider =>
        {
            var current = section.Get<DocumentAiWorkerOptions>() ?? new DocumentAiWorkerOptions();
            current.Choice = AiModelSettings.Read(provider.GetRequiredService<HIMSDbContext>()).Documents;
            current.VisionModel = current.Choice.Selected(current.VisionModel);
            return current;
        });
        services.AddDbContextPool<HIMSDbContext>(db =>
            db.UseSqlServer(
                host.Configuration["CONNECTION_STRING"] ??
                host.Configuration.GetConnectionString("Hims")));
        services.AddHttpClient<IOllamaClient, OllamaClient>((provider, client) =>
        {
            if (Uri.TryCreate(options.OllamaBaseUrl, UriKind.Absolute, out var uri))
                client.BaseAddress = uri;
            client.Timeout = TimeSpan.FromSeconds(options.RequestTimeoutSeconds);
        }).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false });
        services.AddScoped<DocumentAiJobProcessor>();
        services.AddHostedService<DocumentAiWorker>();
    })
    .Build()
    .RunAsync();
