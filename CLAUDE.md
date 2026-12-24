# CLAUDE.md

Wolfe.Toolbox is a NuGet package of small types shared by Tom's projects (Ritten, Wolfe.Lab). Ritten builds and releases it, as described in `ritten.json`.

## Commands

```sh
dotnet tool restore                                  # once
dotnet ritten build                                  # clean, format check, compile, test, coverage
dotnet ritten check                                  # build + release validation (what CI runs)
dotnet test --filter-class "*ReturnConversionTests"  # one class
```

`dotnet ritten deploy` publishes for real. CI runs it by `workflow_dispatch`; never run it locally without `--dry-run`.

## Conventions

- The version is in `Directory.Build.props`. A new version needs its own heading in `CHANGELOG.md`.
- The package takes no dependencies, and targets net10.0 and net11.0. `Compatibility/UnionAttribute.cs` supplies what net10.0 lacks for unions.
- `ErrorKind` is closed on purpose. New classifications belong on types derived from `Error`.
- Returning a result must never need a cast. A new conversion gets a test in `ReturnConversionTests`, for both result types.
- Every public member has an XML doc comment, and warnings are errors.
