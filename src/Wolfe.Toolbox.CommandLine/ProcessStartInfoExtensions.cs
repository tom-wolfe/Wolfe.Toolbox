using System.Diagnostics;

namespace Wolfe.Toolbox.CommandLine;

/// <summary>
/// Extension methods for <see cref="ProcessStartInfo"/>.
/// </summary>
public static class ProcessStartInfoExtensions
{
    extension(ProcessStartInfo start)
    {
        /// <summary>
        /// Runs the process on this app's own terminal until it exits, so a shell or an interactive tool works as if typed.
        /// </summary>
        /// <remarks>
        /// Ctrl+C reaches the process as well, so cancelling waits for it to stop rather than leaving it on the terminal.
        /// System.CommandLine only waits for <c>InvocationConfiguration.ProcessTerminationTimeout</c>, two seconds by default.
        /// </remarks>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>The exit code of the process.</returns>
        /// <exception cref="OperationCanceledException">It was cancelled, and the process has exited.</exception>
        public async Task<int> RunAttached(CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            using var process = Process.Start(start) ?? throw new InvalidOperationException($"Could not start {start.FileName}.");
            try
            {
                await process.WaitForExitAsync(ct);
            }
            catch (OperationCanceledException)
            {
                await process.WaitForExitAsync(CancellationToken.None);
                throw;
            }

            return process.ExitCode;
        }
    }
}
