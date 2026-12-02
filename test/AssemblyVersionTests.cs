namespace UnDotNet.BootstrapEmail.Tests;

[TestClass]
public class AssemblyVersionTests
{
    [TestMethod]
    public void ShouldNeverBeLowerThanAnAlreadyShippedAssemblyVersion()
    {
        // 1.1.2 shipped as 1.1.2.0; apps built against it fail to load a lower AssemblyVersion
        var version = typeof(BootstrapCompiler).Assembly.GetName().Version!;
        version.ShouldBeGreaterThanOrEqualTo(new Version(1, 1, 2, 0));
    }
}
