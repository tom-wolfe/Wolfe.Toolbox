using Spectre.Console;

namespace Wolfe.Toolbox.Spectre;

/// <summary>
/// Extension methods for <see cref="IAnsiConsole"/>.
/// </summary>
public static class AnsiConsoleExtensions
{
    extension(IAnsiConsole console)
    {
        /// <summary>
        /// Asks the user to approve something, which takes a whole <c>yes</c>. Asks nothing when nobody is at a terminal.
        /// </summary>
        /// <param name="question">What to ask, as plain text: "Delete the database?".</param>
        /// <param name="ct">Cancellation token.</param>
        public async Task<Approval> RequestApproval(string question, CancellationToken ct = default)
        {
            if (!console.Profile.Capabilities.Interactive)
            {
                return Approval.Unavailable;
            }

            var prompt = new TextPrompt<string>($"{Markup.Escape(question)} Only [green]yes[/] will be accepted:").AllowEmpty();
            var answer = await console.PromptAsync(prompt, ct);
            return string.Equals(answer.Trim(), "yes", StringComparison.OrdinalIgnoreCase) ? Approval.Approved : Approval.Declined;
        }
    }
}
