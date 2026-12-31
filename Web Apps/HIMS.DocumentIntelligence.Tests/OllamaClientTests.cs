using System.Net;
using HIMS.DocumentIntelligenceWorker;
using Xunit;

namespace HIMS.DocumentIntelligence.Tests;

public sealed class OllamaClientTests
{
    [Fact]
    public async Task Unavailable_runtime_reports_unhealthy()
    {
        var options = new DocumentAiWorkerOptions
        {
            OllamaBaseUrl = "http://127.0.0.1:1"
        };
        var client = new OllamaClient(
            new HttpClient { BaseAddress = new Uri(options.OllamaBaseUrl), Timeout = TimeSpan.FromMilliseconds(100) },
            options);

        Assert.False(await client.IsHealthyAsync(CancellationToken.None));
    }

    [Fact]
    public async Task Malformed_json_is_rejected()
    {
        await using var server = await FakeOllamaServer.StartAsync("{not-json", TimeSpan.Zero);
        var client = server.CreateClient(new DocumentAiWorkerOptions());

        await Assert.ThrowsAsync<InvalidDataException>(() =>
            client.AnalyzePageAsync(new byte[] { 1 }, "HospitalID", new[] { "en" },
                CancellationToken.None));
    }

    [Fact]
    public async Task Timeout_cancels_analysis()
    {
        await using var server = await FakeOllamaServer.StartAsync(
            "{\"message\":{\"content\":\"{}\"}}", TimeSpan.FromSeconds(2));
        var client = server.CreateClient(new DocumentAiWorkerOptions());
        using var cancellation = new CancellationTokenSource(50);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.AnalyzePageAsync(new byte[] { 1 }, "HospitalID", new[] { "en" },
                cancellation.Token));
    }
}

internal sealed class FakeOllamaServer : IAsyncDisposable
{
    private readonly HttpListener _listener = new();
    private readonly CancellationTokenSource _cancellation = new();
    private readonly Task _worker;
    private readonly Uri _baseUri;
    private readonly string _response;
    private readonly TimeSpan _delay;

    private FakeOllamaServer(Uri baseUri, string response, TimeSpan delay)
    {
        _baseUri = baseUri;
        _response = response;
        _delay = delay;
        _listener.Prefixes.Add(baseUri.AbsoluteUri);
        _listener.Start();
        _worker = RunAsync();
    }

    public static Task<FakeOllamaServer> StartAsync(string response, TimeSpan delay)
    {
        var port = FreePort();
        return Task.FromResult(new FakeOllamaServer(
            new Uri($"http://127.0.0.1:{port}/"), response, delay));
    }

    public OllamaClient CreateClient(DocumentAiWorkerOptions options)
    {
        options.OllamaBaseUrl = _baseUri.ToString();
        return new OllamaClient(new HttpClient
        {
            BaseAddress = _baseUri,
            Timeout = TimeSpan.FromSeconds(5)
        }, options);
    }

    private async Task RunAsync()
    {
        while (!_cancellation.IsCancellationRequested)
        {
            HttpListenerContext context;
            try { context = await _listener.GetContextAsync(); }
            catch (HttpListenerException) when (_cancellation.IsCancellationRequested) { return; }
            catch (ObjectDisposedException) when (_cancellation.IsCancellationRequested) { return; }
            try
            {
                await Task.Delay(_delay, _cancellation.Token);
                var bytes = System.Text.Encoding.UTF8.GetBytes(_response);
                context.Response.StatusCode = 200;
                context.Response.ContentType = "application/json";
                context.Response.ContentLength64 = bytes.Length;
                await context.Response.OutputStream.WriteAsync(
                    bytes, _cancellation.Token);
                context.Response.Close();
            }
            catch (OperationCanceledException) { }
        }
    }

    private static int FreePort()
    {
        var listener = new System.Net.Sockets.TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        var port = ((System.Net.IPEndPoint)listener.LocalEndpoint).Port;
        listener.Stop();
        return port;
    }

    public async ValueTask DisposeAsync()
    {
        _cancellation.Cancel();
        _listener.Close();
        try { await _worker; }
        catch (HttpListenerException) { }
    }
}
