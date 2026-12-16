using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Tests.Core;

[TestClass]
public sealed class ChatMessageTests
{
    [TestMethod]
    public void Create_NormalizesRoleAndTrimsContent()
    {
        var createdAt = DateTimeOffset.Parse("2026-12-16T12:00:00Z");

        var message = ChatMessage.Create(" USER ", "  Hello SHADOW  ", createdAt);

        Assert.AreEqual("user", message.Role);
        Assert.AreEqual("Hello SHADOW", message.Content);
        Assert.AreEqual(createdAt, message.CreatedAt);
    }

    [DataTestMethod]
    [DataRow("system")]
    [DataRow("user")]
    [DataRow("assistant")]
    [DataRow("tool")]
    public void Create_AcceptsSupportedRoles(string role)
    {
        var message = ChatMessage.Create(role, "test");

        Assert.AreEqual(role, message.Role);
    }

    [DataTestMethod]
    [DataRow("developer")]
    [DataRow("function")]
    public void Create_RejectsUnsupportedRoles(string role)
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => ChatMessage.Create(role, "test"));
    }

    [TestMethod]
    public void Create_RejectsEmptyContent()
    {
        Assert.ThrowsException<ArgumentException>(() => ChatMessage.Create("user", "  "));
    }

    [TestMethod]
    public void Create_RejectsMissingRole()
    {
        Assert.ThrowsException<ArgumentException>(() => ChatMessage.Create("", "test"));
        Assert.ThrowsException<ArgumentException>(() => ChatMessage.Create(" ", "test"));
    }
}
