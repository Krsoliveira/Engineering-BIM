using System.Reflection;
using System.Text.Json;
using System.Xml.Linq;
using ArchUnitNET.Loader;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

public sealed class ArchitectureTests
{
    private static readonly string Root = FindRoot();

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "EngineeringBim.slnx"))) return dir.FullName;
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }

    private static string Folder(string layer) => Path.Combine(Root, "src", "EngineeringBim." + layer);
    private static string Project(string layer) => Path.Combine(Folder(layer), $"EngineeringBim.{layer}.csproj");
    private static XElement Xml(string layer) => XElement.Load(Project(layer));

    // ARCH-001/002/006/008/009/010/011: exact outgoing edges for both current projects.
    [Theory]
    [InlineData("Domain")]
    [InlineData("Application")]
    public void DeclaredAndRestoredEdgesMatchTheCoreGraph(string layer)
    {
        string[] expected = layer == "Domain" ? [] : [Project("Domain")];
        var declared = Xml(layer).Descendants("ProjectReference")
            .Select(e => Path.GetFullPath(e.Attribute("Include")!.Value, Folder(layer))).ToArray();
        Assert.Equal(expected, declared);
        using var assets = JsonDocument.Parse(File.ReadAllText(Path.Combine(Folder(layer), "obj", "project.assets.json")));
        var frameworks = assets.RootElement.GetProperty("project").GetProperty("restore").GetProperty("frameworks");
        Assert.Single(frameworks.EnumerateObject());
        var restored = frameworks.GetProperty("net10.0").GetProperty("projectReferences")
            .EnumerateObject().Select(p => p.Name).ToArray();
        Assert.Equal(expected, restored);
    }

    // ARCH-003/004/005/007/012
    [Theory]
    [InlineData("Domain")]
    [InlineData("Application")]
    public void CoreIsPortableAndHasNoDirectAssemblyReferences(string layer)
    {
        var project = Xml(layer);
        Assert.Equal("net10.0", Assert.Single(project.Descendants("TargetFramework")).Value);
        Assert.Empty(project.Descendants("Reference"));
        Assert.Empty(project.Descendants("FrameworkReference"));
        foreach (var flag in new[] { "UseWPF", "UseWindowsForms" })
            Assert.DoesNotContain(project.Descendants(flag), e => bool.TryParse(e.Value, out var enabled) && enabled);
    }

    [Fact]
    public void DomainHasNoExternalPackages()
    {
        Assert.Empty(Xml("Domain").Descendants("PackageReference"));
        using var assets = JsonDocument.Parse(File.ReadAllText(Path.Combine(Folder("Domain"), "obj", "project.assets.json")));
        Assert.Empty(assets.RootElement.GetProperty("libraries").EnumerateObject());
    }

    [Fact]
    public void TestProjectsDoNotReferenceRevit()
    {
        foreach (var file in Directory.GetFiles(Path.Combine(Root, "tests"), "*.csproj", SearchOption.AllDirectories))
        {
            var project = XElement.Load(file);
            foreach (var item in project.Descendants().Where(e => e.Name.LocalName is "Reference" or "PackageReference" or "ProjectReference"))
                Assert.DoesNotContain("Revit", item.ToString(), StringComparison.OrdinalIgnoreCase);
        }
    }

    [Fact]
    public void DomainTypesDoNotDependOnApplication()
    {
        var domain = Assembly.Load("EngineeringBim.Domain");
        var application = Assembly.Load("EngineeringBim.Application");
        var architecture = new ArchLoader().LoadAssemblies(domain, application).Build();
        foreach (var type in architecture.Types.Where(t => t.FullName.StartsWith("EngineeringBim.Domain.", StringComparison.Ordinal)))
            Assert.DoesNotContain(type.Dependencies, d => d.Target.FullName.StartsWith("EngineeringBim.Application.", StringComparison.Ordinal));
    }
}
