using System.Diagnostics;

namespace BookCatalog.Functions.Tests;

internal static class FunctionsHostReadiness
{
    public static Task ObserveStartup(Process host)
    {
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        host.OutputDataReceived += (_, args) =>
        {
            if (args.Data?.Contains("Job host started", StringComparison.OrdinalIgnoreCase) == true)
            {
                started.TrySetResult();
            }
        };
        host.BeginOutputReadLine();
        return started.Task;
    }

    public static async Task<HttpResponseMessage> WaitForHostAsync(
        Process host,
        HttpClient client,
        Task hostStarted,
        string path,
        Func<HttpResponseMessage, bool> isReady)
    {
        var deadline = Stopwatch.StartNew();
        while (deadline.Elapsed < TimeSpan.FromSeconds(90) && !host.HasExited)
        {
            try
            {
                var startedBeforeRequest = hostStarted.IsCompletedSuccessfully;
                var response = await client.GetAsync(path);
                if (startedBeforeRequest && isReady(response))
                {
                    return response;
                }
                response.Dispose();
            }
            catch (HttpRequestException)
            {
            }
            catch (TaskCanceledException)
            {
            }
            await Task.Delay(500);
        }
        throw new InvalidOperationException($"Functions host did not become ready at {path}.");
    }
}
