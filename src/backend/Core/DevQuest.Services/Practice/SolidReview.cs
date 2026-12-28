using DevQuest.API.Model.Response;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DevQuest.Services.Practice;




public static class SolidReview
{
    public static Review Analyze(string code, CancellationToken token = default)
    {
        var tree = CSharpSyntaxTree.ParseText(code, cancellationToken: token);
        var errors = Diagnostics.Errors(tree.GetDiagnostics(token));
        if (errors.Length > 0) return new([], errors);
        var root = tree.GetRoot(token);
        var interfaces = root.DescendantNodes().OfType<InterfaceDeclarationSyntax>().ToArray();
        var classes = root.DescendantNodes().OfType<ClassDeclarationSyntax>().ToArray();
        var checkout = classes.FirstOrDefault(c => c.Identifier.ValueText == "Checkout");
        var method = checkout?.Members.OfType<MethodDeclarationSyntax>().FirstOrDefault(m => m.Identifier.ValueText == "Finalizar");
        var contract = interfaces.Any(i => i.Identifier.ValueText == "IDesconto" && HasSignature(i, "Aplicar", "decimal"));
        var discounts = Implementations(classes, "IDesconto")
            .Where(c => c.Members.OfType<MethodDeclarationSyntax>().Any(UsesAmount))
            .Select(c => c.Identifier.ValueText).Distinct().Count();
        var receipt = interfaces.Any(i => i.Identifier.ValueText == "IRecibo" && HasSignature(i, "Enviar", "void"))
            && Implementations(classes, "IRecibo").Any(c => c.Members.OfType<MethodDeclarationSyntax>().Any(SendsReceipt));
        var delegates = method != null && DelegatesTotal(method);
        var clean = checkout != null && method != null && !checkout.DescendantNodes().Any(n =>
            n is IfStatementSyntax or SwitchStatementSyntax or SwitchExpressionSyntax or ConditionalExpressionSyntax
            or ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax
            || n.IsKind(SyntaxKind.MultiplyExpression) || n.IsKind(SyntaxKind.DivideExpression)
            || n is IdentifierNameSyntax id && id.Identifier.ValueText == "Console");
        return new([
            new("Contrato de desconto",contract,"Declare IDesconto com decimal Aplicar(decimal valor)."),
            new("Duas regras independentes",discounts>=2,"Crie duas classes que implementem IDesconto. Cada Aplicar deve usar o valor recebido no cálculo."),
            new("Recibo separado",receipt,"Crie IRecibo com void Enviar(decimal total) e uma classe que use o total, por exemplo com Console.WriteLine(total)."),
            new("Delegação do cálculo e do envio",delegates,"Em Finalizar, receba valor, desconto e recibo. Salve o resultado de desconto.Aplicar(valor) em uma variável, envie essa variável ao recibo e retorne-a."),
            new("Checkout sem regras específicas",clean,"Retire de Checkout a seleção por tipo, os percentuais, o Console e a criação de objetos. A escolha das implementações fica com o chamador.")
        ], []);
    }

    private static IEnumerable<ClassDeclarationSyntax> Implementations(ClassDeclarationSyntax[] classes, string name) =>
        classes.Where(c => c.Identifier.ValueText != "Checkout" && !c.Modifiers.Any(SyntaxKind.AbstractKeyword)
            && c.BaseList?.Types.Any(t => t.Type.ToString() == name) == true);

    private static bool HasSignature(InterfaceDeclarationSyntax type, string name, string result) =>
        type.Members.OfType<MethodDeclarationSyntax>().Any(m => Matches(m, name, result));

    private static bool Matches(MethodDeclarationSyntax method, string name, string result) =>
        method.Identifier.ValueText == name && method.ReturnType.ToString() == result
        && method.ParameterList.Parameters.Count == 1 && Parameter(method, "decimal") != null;

    private static string? Parameter(MethodDeclarationSyntax m, string type) =>
        m.ParameterList.Parameters.FirstOrDefault(p => p.Type?.ToString() == type)?.Identifier.ValueText;

    private static bool UsesAmount(MethodDeclarationSyntax method)
    {
        if (!Matches(method, "Aplicar", "decimal")) return false;
        var amount = Parameter(method, "decimal");
        var expressions = method.Body?.Statements.OfType<ReturnStatementSyntax>().Select(s => s.Expression)
            ?? [method.ExpressionBody?.Expression];
        return expressions.Any(e => e is not null && e is not ThrowExpressionSyntax
            && e.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(i => i.Identifier.ValueText == amount));
    }

    private static bool SendsReceipt(MethodDeclarationSyntax method) =>
        Matches(method, "Enviar", "void") && method.DescendantNodes().OfType<InvocationExpressionSyntax>()
            .Any(call => call.ArgumentList.DescendantNodes().OfType<IdentifierNameSyntax>()
                .Any(i => i.Identifier.ValueText == Parameter(method, "decimal")));

    private static bool Calls(ExpressionSyntax? expression, string? service, string name, string? arg) =>
        service != null && arg != null && expression is InvocationExpressionSyntax call
        && call.Expression is MemberAccessExpressionSyntax member
        && member.Expression.ToString() == service && member.Name.Identifier.ValueText == name
        && call.ArgumentList.Arguments.Count == 1 && call.ArgumentList.Arguments[0].Expression.ToString() == arg;

    private static bool DelegatesTotal(MethodDeclarationSyntax method)
    {
        if (method.Body is null || method.ReturnType.ToString() != "decimal") return false;
        var statements = method.Body.Statements;
        var amount = Parameter(method, "decimal");
        var discount = Parameter(method, "IDesconto");
        var receipt = Parameter(method, "IRecibo");
        for (var i = 0; i < statements.Count - 2; i++)
        {
            if (statements[i] is not LocalDeclarationStatementSyntax local) continue;
            var variable = local.Declaration.Variables.FirstOrDefault();
            if (!Calls(variable?.Initializer?.Value, discount, "Aplicar", amount)) continue;
            var total = variable!.Identifier.ValueText;
            if (statements[i + 1] is ExpressionStatementSyntax send && Calls(send.Expression, receipt, "Enviar", total)
                && statements[i + 2] is ReturnStatementSyntax result && result.Expression?.ToString() == total) return true;
        }
        return false;
    }
}
