using Xunit;
using SHADOW.Core;

namespace SHADOW.Core.Tests;

public sealed class ChatProviderOptionsTests
{
    [Fact]
    public void BuildsOpenAiCompatibleEndpoint()
    {
        var options = new ChatProviderOptions("https://api.openai.com/v1/", "gpt-model", "secret");

        Assert.Equal("https://api.openai.com/v1/chat/completions", options.GetChatCompletionsUri().ToString());
    }

    [Fact]
    public void AllowsLocalHttpProvider()
    {
        var options = new ChatProviderOptions("http://localhost:11434/v1", "local-model", "local");

        Assert.Equal("http://localhost:11434/v1/chat/completions", options.GetChatCompletionsUri().ToString());
    }

    [Theory]
    [InlineData("http://example.com/v1")]
    [InlineData("not-a-url")]
    public void RejectsInsecureOrInvalidProviderUrl(string url)
    {
        var options = new ChatProviderOptions(url, "model", "key");

        Assert.Throws<ArgumentException>(() => options.GetChatCompletionsUri());
    }

    [Fact]
    public void RejectsMissingApiKey()
    {
        var options = new ChatProviderOptions("https://api.example.com/v1", "model", " ");

        Assert.Throws<ArgumentException>(() => options.GetChatCompletionsUri());
    }
}
