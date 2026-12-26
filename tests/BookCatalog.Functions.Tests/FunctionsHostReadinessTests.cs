using System.Diagnostics;
using System.Net;

namespace BookCatalog.Functions.Tests;

public class FunctionsHostReadinessTests
{
    [Fact]
    public async Task WaitForHostAsync_ResponseBeforeHostStarts_WaitsForStartup()
    {
        var hostStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var requestReceived = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var host = Process.GetCurrentProcess();
        using var client = new HttpClient(new RespondingHandler(requestReceived))
        {
            BaseAddress = new Uri("http://127.0.0.1")
        };

        var ready = FunctionsHostReadiness.WaitForHostAsync(
            host, client, hostStarted.Task, "/api/books", response => response.StatusCode == HttpStatusCode.Unauthorized);
        await requestReceived.Task.WaitAsync(TimeSpan.FromSeconds(5));

        Assert.False(ready.IsCompleted);

        hostStarted.SetResult();
        using var response = await ready.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task WaitForHostAsync_RequestBeforeHostStarts_ProbesAgainAfterStartup()
    {
        var hostStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var host = Process.GetCurrentProcess();
        using var handler = new DelayedRespondingHandler();
        using var client = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1") };

        var ready = FunctionsHostReadiness.WaitForHostAsync(
            host, client, hostStarted.Task, "/api/books", response => response.StatusCode == HttpStatusCode.Unauthorized);
        await handler.FirstRequest.Task.WaitAsync(TimeSpan.FromSeconds(5));
        hostStarted.SetResult();
        handler.CompleteFirstResponse.SetResult();

        using var response = await ready.WaitAsync(TimeSpan.FromSeconds(5));
        Assert.Equal(2, handler.RequestCount);
    }

    private sealed class RespondingHandler(TaskCompletionSource requestReceived) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            requestReceived.TrySetResult();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));
        }
    }

    private sealed class DelayedRespondingHandler : HttpMessageHandler
    {
        public TaskCompletionSource FirstRequest { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public TaskCompletionSource CompleteFirstResponse { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
        public int RequestCount { get; private set; }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            if (++RequestCount == 1)
            {
                FirstRequest.SetResult();
                await CompleteFirstResponse.Task;
            }
            return new HttpResponseMessage(HttpStatusCode.Unauthorized);
        }
    }
}
