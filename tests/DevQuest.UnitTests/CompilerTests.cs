using DevQuest.Services.Practice;
using Xunit;

namespace DevQuest.UnitTests;

public class CompilerTests
{
    [Fact]
    public void ValidCodeIsCompiledWithoutInvokingMethods()
    {
        Assert.Empty(PracticeCompiler.Compile("using System; class Example { public void Run() => throw new Exception(); }", default));
    }

    [Fact]
    public void ResolvesSemanticErrors()
    {
        var result = PracticeCompiler.Compile("class Checkout {\n decimal Total() => ausente; }", default);
        Assert.Contains(result, d => d.Line == 2 && d.Message.Contains("CS0103"));
    }
}
