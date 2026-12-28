using System.Text.RegularExpressions;
using Spectre.Console;

namespace Wolfe.Toolbox.Spectre.Tests;

public sealed class ConsoleFactoryTests
{
    private readonly Dictionary<string, string> _environment = [];
    private readonly StringWriter _writer = new();

    [Fact]
    public void Create_DoesNotWrapRedirectedOutput()
    {
        var line = string.Join(' ', Enumerable.Repeat("word", 100));

        Create().Write(new Padder(new Markup($"[grey]{line}[/]")).Padding(4, 0, 0, 0));

        Lines().ShouldBe([$"    {line}"]);
    }

    [Fact]
    public void Create_KeepsRulesNarrowWhenRedirected()
    {
        Create().Write(new Rule("done").LeftJustified());

        Lines().ShouldHaveSingleItem().Length.ShouldBe(80);
    }

    [Theory]
    [InlineData("40", 40)]
    [InlineData("123", 123)]
    public void Create_TakesItsWidthFromColumns(string columns, int width)
    {
        _environment["COLUMNS"] = columns;

        Create().Write(new Rule());

        Lines().ShouldHaveSingleItem().Length.ShouldBe(width);
    }

    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("wide")]
    public void Create_IgnoresColumnsThatAreNotAWidth(string columns)
    {
        _environment["COLUMNS"] = columns;

        Create().Profile.Width.ShouldBeGreaterThan(1000);
    }

    [Fact]
    public void Create_WritesNoEscapeCodesWithoutColor()
    {
        // Bold is not a color, so turning off color alone would leave it.
        Create(color: false).MarkupLine("[bold red]Environment:[/] production");

        _writer.ToString().ShouldBe($"Environment: production{Environment.NewLine}");
    }

    [Theory]
    [InlineData("1", false)]
    [InlineData("0", false)]
    [InlineData("", true)]
    public void Create_TurnsOffColorWhenNoColorIsNotEmpty(string noColor, bool color)
    {
        _environment["NO_COLOR"] = noColor;

        var console = Create();

        // Spectre reads the real NO_COLOR as well, so color is only certain where that isn't set.
        (console.Profile.Capabilities.ColorSystem != ColorSystem.NoColors)
            .ShouldBe(color && Environment.GetEnvironmentVariable("NO_COLOR") is null);
    }

    private IAnsiConsole Create(bool color = true) => ConsoleFactory.Create(_writer, color, _environment.GetValueOrDefault);

    // Spectre writes escape codes on a CI host, and pads the last line of a block; neither is what these tests are about.
    private string[] Lines() =>
        [.. Regex.Replace(_writer.ToString(), "\\e\\[[0-9;]*m", "").Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.TrimEnd())];
}
