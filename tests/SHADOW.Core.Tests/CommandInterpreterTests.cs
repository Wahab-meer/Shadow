using Microsoft.VisualStudio.TestTools.UnitTesting;
using SHADOW.Core;

namespace SHADOW.Core.Tests;

[TestClass]
public sealed class CommandInterpreterTests
{
    private readonly CommandInterpreter _interpreter = new();

    [DataTestMethod]
    [DataRow("time batao")]
    [DataRow("waqt batao")]
    [DataRow("What time is it?")]
    public void RecognizesTimeCommands(string input) =>
        Assert.AreEqual(CommandKind.TellTime, _interpreter.Interpret(input).Kind);

    [DataTestMethod]
    [DataRow("aaj ki tareekh")]
    [DataRow("tareekh batao")]
    [DataRow("what is the date?")]
    public void RecognizesDateCommands(string input) =>
        Assert.AreEqual(CommandKind.TellDate, _interpreter.Interpret(input).Kind);

    [DataTestMethod]
    [DataRow("calculator kholo", "calculator")]
    [DataRow("open notepad", "notepad")]
    [DataRow("file explorer kholo", "explorer")]
    public void ResolvesApplicationTargets(string input, string expectedTarget)
    {
        var result = _interpreter.Interpret(input);
        Assert.AreEqual(CommandKind.OpenApplication, result.Kind);
        Assert.AreEqual(expectedTarget, result.Target);
    }

    [TestMethod]
    public void RecognizesCancellation()
    {
        Assert.AreEqual(CommandKind.Cancel, _interpreter.Interpret("bas karo").Kind);
    }

    [TestMethod]
    public void UnknownCommandsDoNotBecomeActions()
    {
        var result = _interpreter.Interpret("delete everything");
        Assert.AreEqual(CommandKind.Unknown, result.Kind);
        Assert.IsNull(result.Target);
    }

    [TestMethod]
    public void EmptyInputIsUnknown()
    {
        Assert.AreEqual(CommandKind.Unknown, _interpreter.Interpret("  ").Kind);
    }
}
