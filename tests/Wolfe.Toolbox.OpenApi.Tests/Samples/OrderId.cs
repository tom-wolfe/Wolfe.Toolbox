using Vogen;

namespace Wolfe.Toolbox.OpenApi.Tests.Samples;

/// <summary>
/// A value object that wraps a type with a format of its own.
/// </summary>
[ValueObject<Guid>]
public readonly partial struct OrderId;
