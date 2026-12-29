using EngineeringBim.Application.Features.ProjectProfiles;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

// A API do Revit só existe no aplicativo. Aqui se conferem as regras do ADR-034 no código e o arquivo de exemplo.
public sealed class ProjectProfileCommandTests
{
    [Fact]
    public void TheComparisonIsReadOnly()
    {
        var command = Read("EngineeringBim.Revit.Host/Commands/InspectProjectProfileCommand.cs");
        Assert.Contains("[Transaction(TransactionMode.ReadOnly)]", command, StringComparison.Ordinal);
        Assert.Contains("RevitProfileModelReader.Read(doc)", command, StringComparison.Ordinal);
        var reader = Read("EngineeringBim.Revit/Readers/RevitProfileModelReader.cs");
        foreach (var forbidden in new[] { "Transaction(", ".Set(", ".Delete(", ".Save(", ".SaveAs(" })
            Assert.DoesNotContain(forbidden, reader, StringComparison.Ordinal);
    }

    [Fact]
    public void TheExampleIsValidAndMarkedAsFictitious()
    {
        var profile = ProjectProfile.Parse(Read("EngineeringBim.Revit.Host/Configuration/project-profile.example.json"));
        var result = ProjectProfileValidator.Validate(profile);
        Assert.Empty(result.Errors);
        Assert.All(result.Warnings, warning => Assert.Contains("provisória", warning));
        Assert.Equal(("DRAFT", "EXEMPLO"), (profile.Status, profile.ProjectCode));
        Assert.All(profile.Stories!.SelectMany(story => story.Heights!).Where(height => height.ValueMillimeters is not null),
            height => Assert.StartsWith("EXEMPLO", height.Source));
    }

    private static string Read(string relativePath)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx")))
                return File.ReadAllText(Path.Combine(directory.FullName, "src", relativePath));
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
