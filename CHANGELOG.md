# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.6.0] - 2026-12-28

### Added

- **Writing a file in one step.** `File.WriteAtomic()` and `File.WriteAtomicAsync()` replace a file's contents so that a reader never sees half of them, and a failed write leaves the old file as it was. The file keeps its permissions, or can be made readable by its owner only.

## [0.5.0] - 2026-12-28

### Added

- **Commands that return results.** `SetResultAction()` takes an action that returns a `Result<int>` or a `Result<Success>`, writes its errors to standard error, and exits with 1. `Wolfe.Toolbox.CommandLine` now depends on `Wolfe.Toolbox`.
- **Running a process on the app's own terminal.** `ProcessStartInfo.RunAttached()` returns its exit code, and waits for it to stop on Ctrl+C.
- **Opening the browser.** `SystemBrowser.Open()` opens a web address, or asks the user to when it cannot.
- **Enum values in lower case.** `UseLowerCaseValues()` offers an option's or argument's values that way in help and completions.
- **Spectre consoles that suit a pipe.** A new package, `Wolfe.Toolbox.Spectre`. `ConsoleFactory.Create()` makes a console that doesn't wrap redirected output at 80 columns, and follows `COLUMNS` and `NO_COLOR`.
- **Asking for approval.** `RequestApproval()` takes only a whole `yes`, and says when there is nobody to ask.

## [0.4.0] - 2026-12-28

### Added

- **Shell tab completion for System.CommandLine apps.** A new package, `Wolfe.Toolbox.CommandLine`, replaces `Wolfe.CommandLine` 0.2.0. Everything in it is as it was, except that its namespaces now start with `Wolfe.Toolbox.CommandLine`, and it needs System.CommandLine 3.

## [0.3.0] - 2026-12-26

### Added

- **Value objects in OpenAPI documents.** A new package, `Wolfe.Toolbox.OpenApi`, describes every [Vogen](https://github.com/SteveDunn/Vogen) value object as the type it wraps: in a body, a list, a dictionary, a route or a query. Turn it on with `AddValueObjectSchemas()`.

## [0.2.1] - 2026-12-25

### Fixed

- **An error is never mistaken for a success.** In a method that returns a `Result<object>`, the compiler types `found ? value : error` as an `object`, so the error became the value of a successful result. It now throws.

## [0.2.0] - 2026-12-25

### Added

- **The first error.** `ErrorCollection.FirstError`, for a caller that can act on only one.
- **Errors from a query.** `ToErrors()` turns any sequence of errors into a collection that converts to a result.

## [0.1.0] - 2026-12-24

### Added

- **Results.** `Result<T>` is a value or errors, and `PartialResult<T>` can be both. Both are unions, and values and errors convert to them implicitly.
- **Errors.** `Error` is a kind and a message, compared by value. `ErrorCollection` holds a result's errors, and `ErrorCollector` gathers them.
- **Values for operations that have none.** `Success`, `Accepted`, `Created`, `Updated` and `Deleted`.

[0.6.0]: https://github.com/tom-wolfe/Wolfe.Toolbox/compare/v0.5.0...v0.6.0
[0.5.0]: https://github.com/tom-wolfe/Wolfe.Toolbox/compare/v0.4.0...v0.5.0
[0.4.0]: https://github.com/tom-wolfe/Wolfe.Toolbox/compare/v0.3.0...v0.4.0
[0.3.0]: https://github.com/tom-wolfe/Wolfe.Toolbox/compare/v0.2.1...v0.3.0
[0.2.1]: https://github.com/tom-wolfe/Wolfe.Toolbox/compare/v0.2.0...v0.2.1
[0.2.0]: https://github.com/tom-wolfe/Wolfe.Toolbox/compare/v0.1.0...v0.2.0
[0.1.0]: https://github.com/tom-wolfe/Wolfe.Toolbox/releases/tag/v0.1.0
