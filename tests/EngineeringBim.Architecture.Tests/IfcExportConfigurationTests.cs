using Xunit;

namespace EngineeringBim.Architecture.Tests;

public sealed class IfcExportConfigurationTests
{
    // The Revit API is available only in the host. Check the declared options here.
    [Theory]
    [InlineData("template = IFCParameterTemplate.GetOrCreateInSessionTemplate(document);")]
    [InlineData("template.ExportIFCCommonPropertySets = true;")]
    [InlineData("template.ExportIFCBaseQuantities = true;")]
    [InlineData("template.ExportIFCCommonPropertySets = saved.CommonPropertySets;")]
    [InlineData("template.ExportIFCBaseQuantities = saved.BaseQuantities;")]
    [InlineData("options.ExportBaseQuantities = true;")]
    [InlineData("options.AddOption(\"ExportIFCCommonPropertySets\", \"true\");")]
    [InlineData("options.AddOption(\"ExportUserDefinedPsets\", \"true\");")]
    [InlineData("options.AddOption(\"ExportUserDefinedPsetsFileName\", phaseDefinition);")]
    [InlineData("WriteNew(phaseDefinition, WallPhaseExport.Definition(LabelUtils.GetLabelFor(BuiltInParameter.PHASE_CREATED),")]
    public void IfcExportExplicitlyRequestsBimData(string expected)
    {
        var sourcePath = Path.Combine(FindRoot(), "src", "EngineeringBim.Revit",
            "VisualExports", "RevitVisualExportService.cs");
        var source = File.ReadAllText(sourcePath);
        var start = source.IndexOf("private static string ExportIfc(", StringComparison.Ordinal);
        Assert.True(start >= 0, "O método de exportação IFC não foi encontrado.");
        var end = source.IndexOf("private static VisualExportArtifact DescribeFile(", start, StringComparison.Ordinal);
        Assert.True(end > start, "O fim do método de exportação IFC não foi encontrado.");
        var lines = source[start..end].Split('\n').Select(line => line.Trim());
        Assert.Contains(expected, lines);
    }

    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return directory.FullName;
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
