using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Tests.Core;

[TestClass]
public sealed class OpenAiCompatibleChatProviderTests
{
    [TestMethod]
    public async Task StreamReplyAsync_SendsAuthenticatedStreamingRequestAndYieldsDeltas()
    {
        HttpRequestMessage? capturedRequest = null;
        var handler = new StubHandler((request, _) =>
        {
            capturedRequest = request;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    "data: {\"choices\":[{\"delta\":{\"content\":\"Hello \"}}]}\n\n" +
                    "data: {\"choices\":[{\"delta\":{\"content\":\"world\"}}]}\n\n" +
                    "data: [DONE]\n\n" +
                    "data: {\"choices\":[{\"delta\":{\"content\":\"ignored\"}}]}\n\n",
                    Encoding.UTF8,
                    "text/event-stream")
            });
        });
        using var client = new HttpClient(handler);
        var provider = CreateProvider(client);
        var messages = new[] { ChatMessage.Create("user", "Say hello") };
        var deltas = new List<string>();

        await foreach (var delta in provider.StreamReplyAsync(messages))
            deltas.Add(delta);

        CollectionAssert.AreEqual(new[] { "Hello ", "world" }, deltas);
        Assert.IsNotNull(capturedRequest);
        Assert.AreEqual(HttpMethod.Post, capturedRequest!.Method);
        Assert.AreEqual("https://example.test/v1/chat/completions", capturedRequest.RequestUri!.ToString());
        Assert.AreEqual("Bearer", capturedRequest.Headers.Authorization!.Scheme);
        Assert.AreEqual("test-secret", capturedRequest.Headers.Authorization.Parameter);
        Assert.IsTrue(capturedRequest.Headers.Accept.Any(x => x.MediaType == "text/event-stream"));

        using var body = JsonDocument.Parse(await capturedRequest.Content!.ReadAsStringAsync());
        Assert.AreEqual("test-model", body.RootElement.GetProperty("model").GetString());
        Assert.IsTrue(body.RootElement.GetProperty("stream").GetBoolean());
        Assert.AreEqual("Say hello", body.RootElement.GetProperty("messages")[0].GetProperty("content").GetString());
    }

    [TestMethod]
    public async Task StreamReplyAsync_ThrowsHttpRequestExceptionForFailedResponse()
    {
        var handler = new StubHandler((_, _) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            ReasonPhrase = "Unauthorized",
            Content = new StringContent("invalid credentials")
        }));
        using var client = new HttpClient(handler);
        var provider = CreateProvider(client);

        var error = await Assert.ThrowsExceptionAsync<HttpRequestException>(async () =>
        {
            await foreach (var _ in provider.StreamReplyAsync(new[] { ChatMessage.Create("user", "Hi") })) { }
        });

        Assert.AreEqual(HttpStatusCode.Unauthorized, error.StatusCode);
        StringAssert.Contains(error.Message, "invalid credentials");
    }

    [TestMethod]
    public async Task StreamReplyAsync_RejectsEmptyConversation()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));
        var provider = CreateProvider(client);

        await Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
        {
            await foreach (var _ in provider.StreamReplyAsync(Array.Empty<ChatMessage>())) { }
        });
    }

    private static OpenAiCompatibleChatProvider CreateProvider(HttpClient client) =>
        new(client, new ChatProviderOptions
        {
            BaseUri = new Uri("https://example.test/v1"),
            Model = "test-model",
            ApiKey = "test-secret"
        });

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> responseFactory)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken) =>
            responseFactory(request, cancellationToken);
    }
}
