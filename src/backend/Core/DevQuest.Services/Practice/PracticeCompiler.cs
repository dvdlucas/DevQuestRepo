using DevQuest.API.Model.Response;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.Globalization;

namespace DevQuest.Services.Practice;


internal static class Diagnostics
{
    public static Issue[] Errors(IEnumerable<Diagnostic> diagnostics) =>
        diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Take(8)
            .Select(d => new Issue(d.Location.GetLineSpan().StartLinePosition.Line + 1,
                $"{d.Id} · {d.GetMessage(CultureInfo.GetCultureInfo("pt-BR"))}")).ToArray();
}

public static class PracticeCompiler
{
    // Only runtime references chosen by the application. No project files, scripts or analyzers.
    private static readonly Lazy<MetadataReference[]> References = new(() =>
        ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")!).Split(Path.PathSeparator)
            .Where(path => Path.GetFileName(path) is "System.Private.CoreLib.dll" or "System.Runtime.dll"
                or "System.Console.dll" or "System.Collections.dll" or "System.Linq.dll" or "netstandard.dll")
            .Select(path => MetadataReference.CreateFromFile(path)).ToArray());

    public static Issue[] Compile(string code, CancellationToken token)
    {
        var tree = CSharpSyntaxTree.ParseText(code, cancellationToken: token);
        var compilation = CSharpCompilation.Create("Practice", [tree], References.Value,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, concurrentBuild: false));
        using var output = new MemoryStream();
        return Diagnostics.Errors(compilation.Emit(output, cancellationToken: token).Diagnostics);
    }
}
