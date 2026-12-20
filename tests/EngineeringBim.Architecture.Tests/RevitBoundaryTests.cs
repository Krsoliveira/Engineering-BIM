using System.Xml.Linq;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

public sealed class RevitBoundaryTests
{
    private static readonly string Root = FindRoot();
    private static readonly string Shared = Path.Combine(Root, "src", "Revit.Build.props");
    private static readonly string[] Integration = ["EngineeringBim.Revit", "EngineeringBim.Revit.Host"];

    private static string FindRoot()
    {
        for (var d = new DirectoryInfo(AppContext.BaseDirectory); d != null; d = d.Parent)
            if (File.Exists(Path.Combine(d.FullName, "EngineeringBim.slnx"))) return d.FullName;
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }

    private static string Project(string name) => Path.Combine(Root, "src", name, name + ".csproj");

    // ARCH-015/028/030. Inspect declarations without loading the Windows-only projects.
    [Fact]
    public void OnlyIntegrationProjectsCanImportRevit()
    {
        var solution = XElement.Load(Path.Combine(Root, "EngineeringBim.slnx"));
        var paths = solution.Descendants("Project")
            .Select(p => Path.GetFullPath(p.Attribute("Path")!.Value, Root)).ToArray();
        foreach (var name in Integration) Assert.Contains(Project(name), paths);
        foreach (var path in paths)
        {
            var xml = XElement.Load(path);
            bool allowed = Integration.Any(n => Project(n) == path);
            var imports = xml.Descendants("Import").Select(i =>
                Path.GetFullPath(i.Attribute("Project")!.Value, Path.GetDirectoryName(path)!));
            Assert.Equal(allowed, imports.Contains(Shared, StringComparer.OrdinalIgnoreCase));
            foreach (var item in xml.Descendants().Where(e => e.Name.LocalName is "PackageReference" or "Reference" or "ProjectReference"))
            {
                if (allowed && item.Name.LocalName == "ProjectReference") continue;
                Assert.DoesNotContain("Revit", item.ToString(), StringComparison.OrdinalIgnoreCase);
            }
        }
    }

    // ARCH-021/027
    [Theory]
    [InlineData("EngineeringBim.Revit")]
    [InlineData("EngineeringBim.Revit.Host")]
    public void IntegrationEdgesPointInward(string name)
    {
        var file = Project(name);
        var expected = new List<string> { Project("EngineeringBim.Application") };
        if (name.EndsWith(".Host", StringComparison.Ordinal)) expected.Add(Project("EngineeringBim.Revit"));
        var actual = XElement.Load(file).Descendants("ProjectReference")
            .Select(e => Path.GetFullPath(e.Attribute("Include")!.Value, Path.GetDirectoryName(file)!));
        Assert.Equal(expected.Order(), actual.Order());
    }

    // ARCH-022/023/024
    [Theory]
    [InlineData("TargetFramework", "net10.0-windows")]
    [InlineData("PlatformTarget", "x64")]
    public void IntegrationUsesSharedBuildSettings(string property, string expected)
    {
        Assert.Equal(expected, Assert.Single(XElement.Load(Shared).Descendants(property)).Value);
        foreach (var name in Integration)
            Assert.Empty(XElement.Load(Project(name)).Descendants(property));
    }

    // ARCH-025. ARCH-026 is enforced by CheckRevitOutput during the Windows build.
    [Fact]
    public void AutodeskAssembliesAreProvidedByTheHost()
    {
        var references = XElement.Load(Shared).Descendants("Reference")
            .ToDictionary(e => e.Attribute("Include")!.Value);
        Assert.Equal(2, references.Count);
        foreach (var name in new[] { "RevitAPI", "RevitAPIUI" })
        {
            var item = references[name];
            Assert.Equal("false", item.Attribute("Private")?.Value);
            Assert.Equal($@"$(RevitInstallDir)\{name}.dll", item.Attribute("HintPath")?.Value);
        }
    }
}
