#if NETSTANDARD2_0
// ReSharper disable once CheckNamespace
namespace System.Runtime.CompilerServices;

// netstandard2.0 lacks this type, which the compiler needs for records and init-only setters
internal static class IsExternalInit
{
}
#endif
