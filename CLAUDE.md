# CLAUDE.md

Wolfe.Toolbox is a set of NuGet packages of small building blocks shared by Tom's projects (Ritten, NSchema, Abodio, Wolfe.Lab). Ritten builds and releases it, as described in `ritten.json`.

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
- `Wolfe.Toolbox` takes no dependencies. What needs one goes in a package of its own, named after it, as `Wolfe.Toolbox.OpenApi` is.
- Every package targets net10.0 and net11.0, and all share one version. `Compatibility/UnionAttribute.cs` supplies what net10.0 lacks for unions.
- `ErrorKind` is closed on purpose. New classifications belong on types derived from `Error`.
- Returning a result must never need a cast. A new conversion gets a test in `ReturnConversionTests`, for both result types.
- In `Wolfe.Toolbox.CommandLine`, each `Shell` subclass owns everything specific to its shell. Nothing else switches on shell names.
- `SetResultAction` is not an overload of `SetAction`, whose own overloads would accept the lambda and ignore its errors.
- The completion scripts are snapshot-tested, in `Completions/Snapshots`. Tests give a `CompletionEnvironment` a temporary home, and never touch the real one.
- Every public member has an XML doc comment, and warnings are errors.
