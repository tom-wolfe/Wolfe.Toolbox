#if !NET11_0_OR_GREATER
// The compiler finds this by its full name, so it cannot match its folder.
#pragma warning disable IDE0130
// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;
#pragma warning restore IDE0130

/// <summary>
/// Marks a type as a union for the compiler, where the framework predates the attribute.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
internal sealed class UnionAttribute : Attribute;
#endif
