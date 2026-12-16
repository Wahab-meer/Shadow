using System.Net;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Tests.Core;

[TestClass]
public sealed class OpenAiCompatibleChatProviderTests
{
    [TestMethod]
    public async Task StreamReplyAsync_YieldsTextDeltasInOrder()
    {
        const string events =
            "data: {\"choices\":[{\"delta\":{\"content\":\"Hello \"}}]}\n\n" +
            "data: {\"choices\":[{\"delta\":{\"content\":\"there\"}}]}\n\n" +
            "data: [DONE]\n\n";
        var handler = new RecordingHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(events, Encoding.UTF8, "text/event-stream")
        });
        using var client = new HttpClient(handler);
        var options = new ChatProviderOptions
        {
            BaseUri = new Uri("https://api.example.com/v1"),
            Model = "test-model",
            ApiKey = "secret-test-key"
        };
        var provider = new OpenAiCompatibleChatProvider(client, options);

        var received = new List<string>();
        await foreach (var token in provider.StreamReplyAsync(
            new[] { ChatMessage.Create("user", "Say hello") }))
            received.Add(token);

        CollectionAssert.AreEqual(new[] { "Hello ", "there" }, received);
        Assert.AreEqual("https://api.example.com/v1/chat/completions", handler.RequestUri?.ToString());
        Assert.AreEqual("Bearer", handler.AuthorizationScheme);
        Assert.AreEqual("secret-test-key", handler.AuthorizationParameter);
    }

    [TestMethod]
    public async Task StreamReplyAsync_RejectsEmptyConversation()
    {
        using var client = new HttpClient(new RecordingHandler(
            _ => new HttpResponseMessage(HttpStatusCode.OK)));
        var provider = new OpenAiCompatibleChatProvider(client, new ChatProviderOptions
        {
            BaseUri = new Uri("https://api.example.com/v1"),
            Model = "test-model",
            ApiKey = "secret-test-key"
        });

        await Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
        {
            await foreach (var _ in provider.StreamReplyAsync(Array.Empty<ChatMessage>())) { }
        });
    }

    private sealed class RecordingHandler(
        Func<HttpRequestMessage, HttpResponseMessage> responseFactory) : HttpMessageHandler
    {
        public Uri? RequestUri { get; private set; }
        public string? AuthorizationScheme { get; private set; }
        public string? AuthorizationParameter { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            RequestUri = request.RequestUri;
            AuthorizationScheme = request.Headers.Authorization?.Scheme;
            AuthorizationParameter = request.Headers.Authorization?.Parameter;
            return Task.FromResult(responseFactory(request));
        }
    }
}
