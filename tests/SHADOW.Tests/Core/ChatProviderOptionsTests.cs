using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Tests.Core;

[TestClass]
public sealed class ChatProviderOptionsTests
{
    [TestMethod]
    public void Validate_AllowsHttpsProvider()
    {
        var options = new ChatProviderOptions
        {
            BaseUri = new Uri("https://api.example.com/v1"),
            Model = "chat-model",
            ApiKey = "test-key"
        };

        options.Validate();
    }

    [TestMethod]
    public void Validate_AllowsLoopbackHttpForLocalModels()
    {
        var options = new ChatProviderOptions
        {
            BaseUri = new Uri("http://127.0.0.1:11434/v1"),
            Model = "local-model",
            ApiKey = "local"
        };

        options.Validate();
    }

    [TestMethod]
    public void Validate_RejectsRemoteHttp()
    {
        var options = new ChatProviderOptions
        {
            BaseUri = new Uri("http://example.com/v1"),
            Model = "chat-model",
            ApiKey = "test-key"
        };

        Assert.ThrowsException<ArgumentException>(() => options.Validate());
    }

    [TestMethod]
    public void Validate_RejectsMissingModel()
    {
        var options = new ChatProviderOptions
        {
            BaseUri = new Uri("https://api.example.com/v1"),
            Model = " ",
            ApiKey = "test-key"
        };

        Assert.ThrowsException<ArgumentException>(() => options.Validate());
    }
}
