using DevQuest.Services.Practice;
using Xunit;

namespace DevQuest.UnitTests;

public class SolidReviewTests
{
    private const string Sample = """
        interface IDesconto { decimal Aplicar(decimal valor); }
        class Vip : IDesconto { public decimal Aplicar(decimal v) => v * 0.9m; }
        class Promo : IDesconto { public decimal Aplicar(decimal v) { return v * .8m; } }
        interface IRecibo { void Enviar(decimal total); }
        class Email : IRecibo { public void Enviar(decimal t) => Console.WriteLine(t); }
        class Checkout {
            public decimal Finalizar(decimal valor, IDesconto regra, IRecibo saida) {
                var liquido = regra.Aplicar(valor);
                saida.Enviar(liquido);
                return liquido;
            }
        }
        """;

    [Fact]
    public void AcceptsDelegation() =>
        Assert.All(SolidReview.Analyze(Sample).Checks, check => Assert.True(check.Passed, check.Title));

    [Theory]
    [InlineData("saida.Enviar(liquido);", "// saida.Enviar(liquido);")]
    [InlineData("saida.Enviar(liquido);", "saida.Enviar(valor);")]
    [InlineData("regra.Aplicar(valor)", "valor * .90m")]
    [InlineData("return liquido;", "return valor;")]
    [InlineData("var liquido", "if(valor>100) return 0; var liquido")]
    [InlineData("v * 0.9m", "throw new NotImplementedException()")]
    [InlineData("Console.WriteLine(t)", "throw new Exception()")]
    [InlineData("class Promo", "// class Promo")]
    [InlineData("return v * .8m;", "return 0;")]
    public void RejectsIncompleteStructure(string from, string to)
    {
        var result = SolidReview.Analyze(Sample.Replace(from, to));
        Assert.Contains(result.Checks, c => !c.Passed);
    }

    [Fact]
    public void ReportsSyntaxLine()
    {
        var result = SolidReview.Analyze("class Checkout {\n void Bad( { }");
        Assert.Equal(2, result.Errors[0].Line);
    }
}
