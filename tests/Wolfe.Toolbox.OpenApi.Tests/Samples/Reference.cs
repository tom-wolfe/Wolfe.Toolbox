using Vogen;

namespace Wolfe.Toolbox.OpenApi.Tests.Samples;

/// <summary>
/// A value object that is a class, and names its type without generics.
/// </summary>
[ValueObject(typeof(string))]
public sealed partial class Reference;
