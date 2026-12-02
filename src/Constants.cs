
using System.Reflection;

namespace UnDotNet.BootstrapEmail;

public class Constants
{
    // AssemblyVersion is pinned to the major version for strong naming, so the file version carries the release
    public static string? Version =>
        typeof(Constants).Assembly.GetCustomAttribute<AssemblyFileVersionAttribute>() is { } attr
            ? System.Version.Parse(attr.Version).ToString(3)
            : null;
    public static string SassCacheHead { get; set; } = "";
    public static string SassCacheEmail { get; set; } = "";
}