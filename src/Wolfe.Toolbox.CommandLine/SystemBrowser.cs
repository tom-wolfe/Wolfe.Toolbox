using System.ComponentModel;
using System.Diagnostics;

namespace Wolfe.Toolbox.CommandLine;

/// <summary>
/// The user's default browser.
/// </summary>
public static class SystemBrowser
{
    // Some openers run for as long as the browser does. One that is still going after this has opened it.
    private static readonly TimeSpan OpenerTimeout = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Opens an address, or asks the user to open it when there is no browser to open it in.
    /// </summary>
    /// <param name="address">The address to open: http or https.</param>
    /// <param name="messages">Where to ask the user, usually standard error.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <exception cref="ArgumentException">The address is not http or https.</exception>
    public static Task Open(Uri address, TextWriter messages, CancellationToken ct = default) =>
        Open(address, messages, Opener(), OpenerTimeout, ct);

    /// <param name="address">The address to open.</param>
    /// <param name="messages">Where to ask the user.</param>
    /// <param name="opener">The command that opens an address, or null for the Windows shell.</param>
    /// <param name="timeout">How long the opener has to fail.</param>
    /// <param name="ct">Cancellation token.</param>
    internal static async Task Open(Uri address, TextWriter messages, string? opener, TimeSpan timeout, CancellationToken ct)
    {
        // The system opens other schemes in whatever app claims them, and files by running them.
        if (!address.IsAbsoluteUri || (address.Scheme != Uri.UriSchemeHttp && address.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("Only an http or https address opens in a browser.", nameof(address));
        }

        if (!await TryOpen(address, opener, timeout, ct))
        {
            await messages.WriteLineAsync($"Could not open a browser. Open this address yourself: {address.AbsoluteUri}".AsMemory(), ct);
        }
    }

    private static string? Opener() => OperatingSystem.IsWindows() ? null : OperatingSystem.IsMacOS() ? "open" : "xdg-open";

    private static async Task<bool> TryOpen(Uri address, string? opener, TimeSpan timeout, CancellationToken ct)
    {
        try
        {
            using var process = Process.Start(StartInfo(address, opener));
            if (process is null || opener is null)
            {
                // The Windows shell hands the address to a browser that is already running, and throws when it cannot.
                return true;
            }

            await process.WaitForExitAsync(ct).WaitAsync(timeout, ct);
            return process.ExitCode == 0;
        }
        catch (TimeoutException)
        {
            return true;
        }
        catch (Win32Exception)
        {
            return false;
        }
    }

    // Through a shell, to keep what the browser prints out of the app's own output, even after the app has exited.
    private static ProcessStartInfo StartInfo(Uri address, string? opener) => opener is null
        ? new ProcessStartInfo(address.AbsoluteUri) { UseShellExecute = true }
        : new ProcessStartInfo("/bin/sh", ["-c", "exec \"$0\" \"$1\" >/dev/null 2>&1", opener, address.AbsoluteUri]);
}
