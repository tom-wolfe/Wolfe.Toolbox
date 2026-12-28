using System.Text;

namespace Wolfe.Toolbox.Files;

/// <summary>
/// Extension methods for <see cref="File"/>.
/// </summary>
public static class FileExtensions
{
    private const UnixFileMode OwnerOnly = UnixFileMode.UserRead | UnixFileMode.UserWrite;

    extension(File)
    {
        /// <summary>
        /// Writes text to a file as UTF-8, so that a reader sees the old contents or the new, never part of them.
        /// </summary>
        /// <remarks>
        /// The contents go to a temporary file beside it, which then takes its place. If that fails, the old file is
        /// left as it was. A symbolic link at <paramref name="path"/> is replaced, not followed.
        /// </remarks>
        /// <param name="path">The file to write. Its directory must exist.</param>
        /// <param name="contents">The text to write.</param>
        /// <param name="ownerOnly">
        /// Whether only the file's owner can read and write it, from the moment it is created. Otherwise it keeps the
        /// permissions of the file it replaces, if there is one. Permissions are not changed on Windows.
        /// </param>
        public static void WriteAtomic(string path, string contents, bool ownerOnly = false) =>
            File.WriteAtomic(path, Encoding.UTF8.GetBytes(contents), ownerOnly);

        /// <summary>
        /// Writes bytes to a file, so that a reader sees the old contents or the new, never part of them.
        /// </summary>
        /// <inheritdoc cref="WriteAtomic(string, string, bool)" path="/remarks"/>
        /// <param name="path">The file to write. Its directory must exist.</param>
        /// <param name="contents">The bytes to write.</param>
        /// <param name="ownerOnly">
        /// Whether only the file's owner can read and write it, from the moment it is created. Otherwise it keeps the
        /// permissions of the file it replaces, if there is one. Permissions are not changed on Windows.
        /// </param>
        public static void WriteAtomic(string path, ReadOnlySpan<byte> contents, bool ownerOnly = false)
        {
            var target = Path.GetFullPath(path);
            var temporary = TemporaryFor(target);
            try
            {
                using (var stream = Create(temporary, ModeFor(target, ownerOnly)))
                {
                    stream.Write(contents);
                    stream.Flush(flushToDisk: true);
                }

                File.Move(temporary, target, overwrite: true);
            }
            catch
            {
                TryDelete(temporary);
                throw;
            }
        }

        /// <summary>
        /// Writes text to a file as UTF-8, so that a reader sees the old contents or the new, never part of them.
        /// </summary>
        /// <inheritdoc cref="WriteAtomic(string, string, bool)" path="/remarks"/>
        /// <param name="path">The file to write. Its directory must exist.</param>
        /// <param name="contents">The text to write.</param>
        /// <param name="ownerOnly">
        /// Whether only the file's owner can read and write it, from the moment it is created. Otherwise it keeps the
        /// permissions of the file it replaces, if there is one. Permissions are not changed on Windows.
        /// </param>
        /// <param name="ct">Cancellation token.</param>
        public static Task WriteAtomicAsync(string path, string contents, bool ownerOnly = false, CancellationToken ct = default) =>
            File.WriteAtomicAsync(path, Encoding.UTF8.GetBytes(contents), ownerOnly, ct);

        /// <summary>
        /// Writes bytes to a file, so that a reader sees the old contents or the new, never part of them.
        /// </summary>
        /// <inheritdoc cref="WriteAtomic(string, string, bool)" path="/remarks"/>
        /// <param name="path">The file to write. Its directory must exist.</param>
        /// <param name="contents">The bytes to write.</param>
        /// <param name="ownerOnly">
        /// Whether only the file's owner can read and write it, from the moment it is created. Otherwise it keeps the
        /// permissions of the file it replaces, if there is one. Permissions are not changed on Windows.
        /// </param>
        /// <param name="ct">Cancellation token.</param>
        public static async Task WriteAtomicAsync(string path, ReadOnlyMemory<byte> contents, bool ownerOnly = false, CancellationToken ct = default)
        {
            ct.ThrowIfCancellationRequested();
            var target = Path.GetFullPath(path);
            var temporary = TemporaryFor(target);
            try
            {
                await using (var stream = Create(temporary, ModeFor(target, ownerOnly)))
                {
                    await stream.WriteAsync(contents, ct);
                    stream.Flush(flushToDisk: true);
                }

                File.Move(temporary, target, overwrite: true);
            }
            catch
            {
                TryDelete(temporary);
                throw;
            }
        }
    }

    // In the same directory, since a move is only atomic within a volume.
    private static string TemporaryFor(string target) => $"{target}.{Guid.NewGuid():N}.tmp";

    private static UnixFileMode? ModeFor(string target, bool ownerOnly)
    {
        if (OperatingSystem.IsWindows())
        {
            return null;
        }

        if (ownerOnly)
        {
            return OwnerOnly;
        }

        return File.Exists(target) ? File.GetUnixFileMode(target) : null;
    }

    private static FileStream Create(string path, UnixFileMode? mode)
    {
        var options = new FileStreamOptions { Mode = FileMode.CreateNew, Access = FileAccess.Write };
        if (mode is not { } exact || OperatingSystem.IsWindows())
        {
            return new FileStream(path, options);
        }

        options.UnixCreateMode = exact;
        var stream = new FileStream(path, options);
        try
        {
            // The umask may have taken permissions away as it was created.
            File.SetUnixFileMode(stream.SafeFileHandle, exact);
            return stream;
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    // A file left behind is harmless, and must not hide why the write failed.
    private static void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
        }
    }
}
