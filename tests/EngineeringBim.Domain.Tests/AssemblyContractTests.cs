using System.Reflection;
using System.Runtime.Versioning;
using Xunit;

namespace EngineeringBim.Domain.Tests;

public sealed class AssemblyContractTests
{
    private static readonly Assembly Core = Assembly.Load("EngineeringBim.Domain");

    [Fact]
    public void CoreTargetsPortableNet10()
    {
        Assert.Equal(".NETCoreApp,Version=v10.0",
            Core.GetCustomAttribute<TargetFrameworkAttribute>()?.FrameworkName);
        Assert.Null(Core.GetCustomAttribute<TargetPlatformAttribute>());
    }

    [Fact]
    public void CoreDoesNotLoadAdaptersOrTestLibraries()
    {
        foreach (var reference in Core.GetReferencedAssemblies())
        {
            var name = reference.Name!;
            Assert.True(name == "System.Runtime" || name.StartsWith("System.", StringComparison.Ordinal),
                $"Unexpected dependency: {name}");
            Assert.DoesNotContain(name, new[] { "System.Windows.Forms", "System.Xaml", "System.Windows.Extensions" });
        }
    }
}
