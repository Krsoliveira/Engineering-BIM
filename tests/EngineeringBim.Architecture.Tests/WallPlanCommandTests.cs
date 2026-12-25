using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

// A API do Revit só existe no aplicativo. Aqui se conferem as regras do ADR-030 no código e o arquivo de exemplo.
public sealed class WallPlanCommandTests
{
    [Fact]
    public void PreviewIsReadOnly()
    {
        var source = Read("src/EngineeringBim.Revit.Host/Commands/PreviewWallPlanCommand.cs");
        Assert.Contains("[Transaction(TransactionMode.ReadOnly)]", source, StringComparison.Ordinal);
        Assert.DoesNotContain("RevitWallPlanService", source, StringComparison.Ordinal);
    }

    [Fact]
    public void WallsAreCreatedOnlyAfterThePlanIsConfirmed()
    {
        var source = Read("src/EngineeringBim.Revit.Host/Commands/ApplyWallPlanCommand.cs");
        int confirmation = source.IndexOf("if (!Confirm(app, document, configuration, preview)) return Result.Cancelled;", StringComparison.Ordinal);
        Assert.InRange(confirmation, 0, source.IndexOf("service.Apply(document, configuration)", StringComparison.Ordinal));
    }

    [Fact]
    public void TheWindowRefusesUnlessTheConfirmationButtonIsPressed()
    {
        var source = Read("src/EngineeringBim.Revit.Host/Dialogs/WallPlanPreviewDialog.cs");
        Assert.Contains("(refuse.IsDefault, refuse.IsCancel) = (true, true);", source, StringComparison.Ordinal);
        Assert.Contains("return ShowDialog() == true;", source, StringComparison.Ordinal);
        Assert.Equal(2, source.Split("DialogResult = true").Length);
    }

    [Theory]
    [InlineData("RevitWallPlanReader.cs")]
    [InlineData("RevitWallPlanService.cs")]
    [InlineData("ManagedWallStorage.cs")]
    public void ExistingElementsAreNeverDeletedOrMoved(string file)
    {
        var source = Read("src/EngineeringBim.Revit/WallPlanning/" + file);
        foreach (var forbidden in new[] { ".Delete(", "ElementTransformUtils", ".Curve =", "ChangeTypeId(", ".Save(", ".SaveAs(" })
            Assert.DoesNotContain(forbidden, source, StringComparison.Ordinal);
    }

    [Fact]
    public void TheModelIsReadAgainBeforeTheCommit()
    {
        var source = Read("src/EngineeringBim.Revit/WallPlanning/RevitWallPlanService.cs");
        int check = source.IndexOf("EnsureModelMatchesTheFile(document, configuration);", StringComparison.Ordinal);
        Assert.InRange(check, 0, source.IndexOf("transaction.Commit()", StringComparison.Ordinal));
    }

    [Fact]
    public void TheExampleFileIsValidAndCloses()
    {
        var result = WallLayoutResolver.Resolve(WallPlanConfiguration.Parse(Read("src/EngineeringBim.Revit.Host/Configuration/wall-plan.example.json")));
        Assert.Empty(result.Problems);
        Assert.Equal((9, 0d, 0d), (result.Layout!.Walls.Count, result.Layout.WidthDifferenceMillimeters, result.Layout.DepthDifferenceMillimeters));
    }

    private static string Read(string relativePath)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return File.ReadAllText(Path.Combine(directory.FullName, relativePath));
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
