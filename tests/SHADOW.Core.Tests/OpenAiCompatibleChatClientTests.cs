using Xunit;
using System.Net;
using System.Text;
using System.Text.Json;
using SHADOW.Core;

namespace SHADOW.Core.Tests;

public sealed class OpenAiCompatibleChatClientTests
{
    [Fact]
    public async Task StreamsChatChunksAndParsesAssistantResponse()
    {
        var handler = new StubHandler(async (request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("Bearer test-key", request.Headers.Authorization?.ToString());
            Assert.Equal("https://api.example.com/v1/chat/completions", request.RequestUri?.ToString());

            using var payload = await JsonDocument.ParseAsync(await request.Content!.ReadAsStreamAsync());
            Assert.True(payload.RootElement.GetProperty("stream").GetBoolean());
            Assert.False(payload.RootElement.TryGetProperty("temperature", out var ignoredTemperature));

            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "data: {\"choices\":[{\"delta\":{\"content\":\"Assalam\"}}]}\n\n" +
                    "data: {\"choices\":[{\"delta\":{\"content\":\"-o-alaikum!\"}}]}\n\n" +
                    "data: [DONE]\n\n",
                    Encoding.UTF8,
                    "text/event-stream")
            };
        });

        using var http = new HttpClient(handler);
        var client = new OpenAiCompatibleChatClient(http);
        var options = new ChatProviderOptions("https://api.example.com/v1", "test-model", "test-key");
        var request = new ChatRequest("test-model", [new ChatMessage("user", "Salam")]);

        var result = await client.SendAsync(request, options);

        Assert.Equal("Assalam-o-alaikum!", result.Content);
        Assert.Equal("test-model", result.Model);
    }


    [Fact]
    public async Task CancelsAnInFlightProviderRequest()
    {
        var requestStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        using var http = new HttpClient(new StubHandler(async (_, token) =>
        {
            requestStarted.SetResult();
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }));
        var client = new OpenAiCompatibleChatClient(http);
        var options = new ChatProviderOptions("https://api.example.com/v1", "model", "key");
        using var cancellation = new CancellationTokenSource();
        await using var response = client.StreamAsync(
            new ChatRequest("model", [new ChatMessage("user", "hello")]),
            options,
            cancellation.Token).GetAsyncEnumerator();

        var pendingRead = response.MoveNextAsync().AsTask();
        await requestStarted.Task.WaitAsync(TimeSpan.FromSeconds(2));
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => pendingRead);
    }

    [Fact]
    public async Task RejectsEmptyConversation()
    {
        using var http = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));
        var client = new OpenAiCompatibleChatClient(http);
        var options = new ChatProviderOptions("https://api.example.com/v1", "model", "key");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.SendAsync(new ChatRequest("model", []), options));
    }

    [Fact]
    public async Task HonorsCancellationBeforeSending()
    {
        using var http = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));
        var client = new OpenAiCompatibleChatClient(http);
        var options = new ChatProviderOptions("https://api.example.com/v1", "model", "key");
        using var cancellation = new CancellationTokenSource();
        await cancellation.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.SendAsync(
                new ChatRequest("model", [new ChatMessage("user", "hello")]),
                options,
                cancellation.Token));
    }

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) => handler(request, cancellationToken);
    }
}
