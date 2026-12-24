using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Desktop;

namespace SHADOW.Core.Tests;

[TestClass]
public sealed class DesktopCommandExecutorTests
{
    private readonly DesktopCommandExecutor _executor = new();

    [TestMethod]
    public void UnknownTextReturnsClarificationInsteadOfExecutingAnything()
    {
        var result = _executor.Execute("delete all my files");
        StringAssert.Contains(result, "samajh nahi");
    }

    [TestMethod]
    public void CancelCommandDoesNotStartAnAction()
    {
        var result = _executor.Execute("bas karo");
        StringAssert.Contains(result, "naya action start nahi");
    }

    [TestMethod]
    public void TimeCommandReturnsAResponse()
    {
        var result = _executor.Execute("time batao");
        StringAssert.Contains(result, "waqt");
    }

    [TestMethod]
    public void DateCommandReturnsAResponse()
    {
        var result = _executor.Execute("aaj ki tareekh");
        StringAssert.Contains(result, "Aaj");
    }
}