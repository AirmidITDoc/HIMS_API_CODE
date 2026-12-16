namespace HIMS.API.Utility
{
    // Restarts document batches interrupted by an API restart, so no separate worker has to be started.
    public sealed class DocumentProcessingResumeService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<DocumentProcessingResumeService> _logger;

        public DocumentProcessingResumeService(
            IServiceScopeFactory scopeFactory, ILogger<DocumentProcessingResumeService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                using var scope = _scopeFactory.CreateScope();
                await scope.ServiceProvider.GetRequiredService<IDocumentProcessingService>().ResumePendingBatchesAsync();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Pending document batches could not be resumed at startup.");
            }
        }
    }
}
