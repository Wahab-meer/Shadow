using Xunit;
using System.Net;
using System.Text;
using SHADOW.Core;

namespace SHADOW.Core.Tests;

public sealed class OpenAiCompatibleChatClientTests
{
    [Fact]
    public async Task SendsChatRequestAndParsesAssistantResponse()
    {
        var handler = new StubHandler((request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("Bearer test-key", request.Headers.Authorization?.ToString());
            Assert.Equal("https://api.example.com/v1/chat/completions", request.RequestUri?.ToString());
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    """{"model":"test-model","choices":[{"message":{"content":"Assalam-o-alaikum!"}}]}""",
                    Encoding.UTF8,
                    "application/json")
            });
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
    public async Task RejectsEmptyConversation()
    {
        using var http = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));
        var client = new OpenAiCompatibleChatClient(http);
        var options = new ChatProviderOptions("https://api.example.com/v1", "model", "key");

        await Assert.ThrowsAsync<ArgumentException>(() =>
            client.SendAsync(new ChatRequest("model", []), options));
    }

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) => handler(request, cancellationToken);
    }
}
