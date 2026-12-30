namespace Smart.Mvvm.Generator.Tests;

using System.Collections.Generic;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Smart.Mvvm;

using SourceGenerateHelper.Testing;

internal static class GeneratorTestHelper
{
    private static GeneratorTestRunner Runner => GeneratorTestRunner
        .For<ObservablePropertyGenerator>()
        .WithReference(typeof(ObservablePropertyAttribute).Assembly)
        .WithDiagnosticPrefix("SMV");

    public static IReadOnlyList<Diagnostic> GetDiagnostics(string source) => Runner.GetDiagnostics(source);

    public static IReadOnlyList<Diagnostic> GetDiagnosticsAll(string source) => Runner.GetDiagnosticsAll(source);

    public static string GetGeneratedSource(string source) => Runner.GetGeneratedSource(source);

    public static string GetAllGeneratedSource(string source) => Runner.Run(source).AllGeneratedText;

    public static IReadOnlyList<string> GetProblemIds(string source) =>
        [.. Runner.GetProblems(source).Select(static x => x.Id)];

    public static IReadOnlyList<string> GetProblemIdsWithoutImplementationOutput(string source) =>
        [.. Runner.WithDisabledOutputs(IncrementalGeneratorOutputKind.Implementation).GetProblems(source).Select(static x => x.Id)];

    public static IReadOnlyList<string> GetProblemIdsWithLanguageVersion(LanguageVersion version, string source) =>
        [.. Runner.WithLanguageVersion(version).GetProblems(source).Select(static x => x.Id)];

    public static (IReadOnlyList<Diagnostic> Problems, string Generated) RunWithoutReactive(string source)
    {
        var (driver, compilation) = Runner.CreateDriver(source);
        var references = compilation.References.Where(static x => Path.GetFileName(x.Display) == "System.Reactive.dll").ToList();
        Assert.NotEmpty(references);

        driver = driver.RunGeneratorsAndUpdateCompilation(compilation.RemoveReferences(references), out var output, out var diagnostics);

        return (
            [.. diagnostics, .. output.GetDiagnostics().Where(static x => x.Severity >= DiagnosticSeverity.Warning)],
            String.Concat(driver.GetRunResult().GeneratedTrees.Select(static x => x.ToString())));
    }

    public static IncrementalRunResult RunIncrementalEdit(string source, string editedSource) =>
        Runner.WithTracking().RunIncrementalEdit(source, editedSource);

    public static IncrementalRunResult RunIncremental(string source, string addedSource) =>
        Runner.WithTracking().RunIncremental(source, addedSource);
}
