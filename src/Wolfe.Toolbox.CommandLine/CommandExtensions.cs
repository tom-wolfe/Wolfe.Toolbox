using System.CommandLine;
using Wolfe.Toolbox.Results;

namespace Wolfe.Toolbox.CommandLine;

/// <summary>
/// Extension methods for <see cref="Command"/>.
/// </summary>
public static class CommandExtensions
{
    // What System.CommandLine exits with for a command line it cannot parse, or an exception.
    private const int Failed = 1;

    // Not overloads of SetAction: its own accept a lambda that returns a result, and would ignore the errors.
    extension(Command command)
    {
        /// <summary>
        /// Sets an action that returns an exit code, or errors. Errors go to standard error, one to a line, and exit with 1.
        /// </summary>
        /// <param name="action">What the command does.</param>
        public void SetResultAction(Func<ParseResult, CancellationToken, Task<Result<int>>> action) =>
            command.SetAction(async (parseResult, ct) => await ExitCode(parseResult, await action(parseResult, ct), code => code));

        /// <summary>
        /// Sets an action that succeeds, or returns errors. Errors go to standard error, one to a line, and exit with 1.
        /// </summary>
        /// <param name="action">What the command does.</param>
        public void SetResultAction(Func<ParseResult, CancellationToken, Task<Result<Success>>> action) =>
            command.SetAction(async (parseResult, ct) => await ExitCode(parseResult, await action(parseResult, ct), _ => 0));

        /// <summary>
        /// Sets an action that returns an exit code, or errors. Errors go to standard error, one to a line, and exit with 1.
        /// </summary>
        /// <param name="action">What the command does.</param>
        public void SetResultAction(Func<ParseResult, Result<int>> action) =>
            command.SetResultAction((parseResult, _) => Task.FromResult(action(parseResult)));

        /// <summary>
        /// Sets an action that succeeds, or returns errors. Errors go to standard error, one to a line, and exit with 1.
        /// </summary>
        /// <param name="action">What the command does.</param>
        public void SetResultAction(Func<ParseResult, Result<Success>> action) =>
            command.SetResultAction((parseResult, _) => Task.FromResult(action(parseResult)));
    }

    private static async Task<int> ExitCode<T>(ParseResult parseResult, Result<T> result, Func<T, int> succeeded) where T : notnull
    {
        if (result.TryGetValue(out var value, out var errors))
        {
            return succeeded(value);
        }

        foreach (var error in errors)
        {
            await parseResult.InvocationConfiguration.Error.WriteLineAsync(error.Message);
        }

        return Failed;
    }
}
