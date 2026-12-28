using System.Globalization;
using Spectre.Console;

namespace Wolfe.Toolbox.Spectre;

/// <summary>
/// Creates consoles that suit a pipe, a file or a CI log as well as a terminal.
/// </summary>
public static class ConsoleFactory
{
    // Wide enough that no real line wraps, but not so wide that what fills the width takes too much memory.
    private const int RedirectedWidth = 32767;

    /// <summary>
    /// Creates a console that writes to <paramref name="writer"/>.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Spectre wraps redirected output at 80 columns. This one doesn't wrap it, and keeps each <see cref="Rule"/> to 80.
    /// Other renderables that are told to expand fill the whole width, so give those a width of their own.
    /// </para>
    /// <para>The <c>COLUMNS</c> environment variable sets the width, and <c>NO_COLOR</c> turns off all styling.</para>
    /// </remarks>
    /// <param name="writer">Where to write, such as <see cref="Console.Out"/> or <see cref="Console.Error"/>.</param>
    /// <param name="color">Whether to allow color and other styling. <c>NO_COLOR</c> wins over it.</param>
    public static IAnsiConsole Create(TextWriter writer, bool color = true) => Create(writer, color, Environment.GetEnvironmentVariable);

    internal static IAnsiConsole Create(TextWriter writer, bool color, Func<string, string?> environment)
    {
        var console = AnsiConsole.Create(Settings(writer, color && string.IsNullOrEmpty(environment("NO_COLOR"))));
        if (int.TryParse(environment("COLUMNS"), NumberStyles.None, CultureInfo.InvariantCulture, out var columns) && columns > 0)
        {
            console.Profile.Width = columns;
        }
        else if (!console.Profile.Out.IsTerminal)
        {
            console.Profile.Width = RedirectedWidth;
            console.Pipeline.Attach(new NarrowRules());
        }

        return console;
    }

    // Without color, the enrichers are off too: on a CI host they turn the escape codes back on.
    private static AnsiConsoleSettings Settings(TextWriter writer, bool color) => color
        ? new AnsiConsoleSettings { Out = new AnsiConsoleOutput(writer) }
        : new AnsiConsoleSettings
        {
            Out = new AnsiConsoleOutput(writer),
            Ansi = AnsiSupport.No,
            ColorSystem = ColorSystemSupport.NoColors,
            Enrichment = new ProfileEnrichment { UseDefaultEnrichers = false }
        };
}
