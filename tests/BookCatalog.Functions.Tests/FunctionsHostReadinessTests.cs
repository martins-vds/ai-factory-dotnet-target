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

    private sealed class RespondingHandler(TaskCompletionSource requestReceived) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            requestReceived.TrySetResult();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized));
        }
    }
}
