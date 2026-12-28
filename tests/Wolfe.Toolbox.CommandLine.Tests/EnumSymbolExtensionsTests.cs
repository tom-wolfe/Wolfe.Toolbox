using System.CommandLine;

namespace Wolfe.Toolbox.CommandLine.Tests;

public sealed class EnumSymbolExtensionsTests
{
    public static TheoryData<Symbol> Symbols =>
    [
        new Option<SampleKind>("--kind").UseLowerCaseValues(),
        new Option<SampleKind?>("--kind").UseLowerCaseValues(),
        new Argument<SampleKind>("kind").UseLowerCaseValues(),
        new Argument<SampleKind?>("kind").UseLowerCaseValues()
    ];

    [Theory]
    [MemberData(nameof(Symbols), DisableDiscoveryEnumeration = true)]
    public void UseLowerCaseValues_OffersThemInCompletions(Symbol symbol) =>
        symbol.GetCompletions(System.CommandLine.Completions.CompletionContext.Empty).Select(item => item.Label)
            .ShouldBe(["postgres", "sqlserver"]);

    [Fact]
    public async Task UseLowerCaseValues_OffersThemInHelp()
    {
        // Arrange
        var root = new RootCommand { new Option<SampleKind>("--kind").UseLowerCaseValues() };
        var output = new StringWriter();

        // Act
        await root.Parse(["--help"]).InvokeAsync(new InvocationConfiguration { Output = output }, TestContext.Current.CancellationToken);

        // Assert
        output.ToString().ShouldContain("<postgres|sqlserver>");
    }

    [Fact]
    public void UseLowerCaseValues_LeavesThemParsing()
    {
        var kind = new Option<SampleKind>("--kind").UseLowerCaseValues();

        new RootCommand { kind }.Parse(["--kind", "sqlserver"]).GetValue(kind).ShouldBe(SampleKind.SqlServer);
    }
}
