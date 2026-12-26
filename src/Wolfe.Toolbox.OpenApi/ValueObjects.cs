namespace Wolfe.Toolbox.OpenApi;

/// <summary>
/// Recognizes Vogen's value objects.
/// </summary>
internal static class ValueObjects
{
    // Matched by name, so the package needs no reference to Vogen. The generic attribute derives from this one.
    private const string Attribute = "Vogen.ValueObjectAttribute";

    /// <summary>
    /// Gets the type that <paramref name="type"/> wraps, or null when it is not a value object. A nullable value object counts as one.
    /// </summary>
    public static Type? Wrapped(Type type)
    {
        var candidate = Nullable.GetUnderlyingType(type) ?? type;
        return candidate.GetCustomAttributes(inherit: false).Any(IsValueObjectAttribute)
            ? candidate.GetProperty("Value")?.PropertyType
            : null;
    }

    private static bool IsValueObjectAttribute(object attribute)
    {
        for (var type = attribute.GetType(); type is not null; type = type.BaseType)
        {
            if (type.FullName == Attribute)
            {
                return true;
            }
        }

        return false;
    }
}
