using System.Text.Json;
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
        int confirmation = source.IndexOf("if (!Confirm(app, document, summary, preview)) return Result.Cancelled;", StringComparison.Ordinal);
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
    [InlineData("WallPlanning/RevitWallPlanReader.cs")]
    [InlineData("WallPlanning/RevitWallPlanService.cs")]
    [InlineData("ModelWriting/ManagedElementStorage.cs")]
    [InlineData("FloorPlanning/RevitFloorCreator.cs")]
    [InlineData("FloorPlanning/RevitFloorPlanReader.cs")]
    [InlineData("InsertPlanning/RevitInsertCreator.cs")]
    [InlineData("InsertPlanning/RevitInsertPlanReader.cs")]
    public void ExistingElementsAreNeverDeletedOrMoved(string file)
    {
        var source = Read("src/EngineeringBim.Revit/" + file);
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
    public void WallsAndFloorsShareOneTransaction()
    {
        var source = Read("src/EngineeringBim.Revit/WallPlanning/RevitWallPlanService.cs");
        int floors = source.IndexOf("RevitFloorCreator.CreateFloors(", StringComparison.Ordinal);
        Assert.InRange(floors, source.IndexOf("transaction.Start()", StringComparison.Ordinal), source.IndexOf("EnsureModelMatchesTheFile(document, configuration);", StringComparison.Ordinal));
        Assert.Equal(2, source.Split("new Transaction(").Length);
        Assert.DoesNotContain("Transaction(", Read("src/EngineeringBim.Revit/FloorPlanning/RevitFloorCreator.cs"), StringComparison.Ordinal);
    }

    [Fact]
    public void DoorsAndWindowsShareTheTransactionOfTheWalls()
    {
        var source = Read("src/EngineeringBim.Revit/WallPlanning/RevitWallPlanService.cs");
        int inserts = source.IndexOf("RevitInsertCreator.Create(", StringComparison.Ordinal);
        Assert.InRange(inserts, source.IndexOf("CreateWalls(document, plan, items, target)", StringComparison.Ordinal), source.IndexOf("EnsureModelMatchesTheFile(document, configuration);", StringComparison.Ordinal));
        Assert.DoesNotContain("Transaction(", Read("src/EngineeringBim.Revit/InsertPlanning/RevitInsertCreator.cs"), StringComparison.Ordinal);
    }

    // ADR-035: a família precisa estar no projeto. O plugin não carrega nem substitui.
    [Fact]
    public void FamiliesAreNeverLoadedOrDuplicated()
    {
        foreach (var file in new[] { "RevitInsertCreator.cs", "RevitInsertPlanReader.cs" })
            foreach (var forbidden in new[] { "LoadFamily", ".Duplicate(", "flipFacing", "flipHand" })
                Assert.DoesNotContain(forbidden, Read("src/EngineeringBim.Revit/InsertPlanning/" + file), StringComparison.Ordinal);
    }

    // Os modelos já salvos guardam estes valores.
    [Theory]
    [InlineData("ac5356c8-5d3d-45e4-bfe3-9be43fb589ee", "EngineeringBimManagedWall", "WallKey")]
    [InlineData("83b9187b-a7ce-4c19-9dae-906e30522416", "EngineeringBimManagedFloor", "FloorKey")]
    [InlineData("d83e5d4d-44bd-485a-bd4e-58ccabc3b85e", "EngineeringBimManagedInsert", "InsertKey")]
    public void TheIdentificationSavedInTheModelsDoesNotChange(string id, string name, string field) =>
        Assert.Contains($"(\"{id}\", \"{name}\", \"{field}\"", Read("src/EngineeringBim.Revit/ModelWriting/ManagedElementStorage.cs"), StringComparison.Ordinal);

    [Fact]
    public void TheExampleFileIsValidAndCloses()
    {
        var result = WallLayoutResolver.Resolve(WallPlanConfiguration.Parse(Read("src/EngineeringBim.Revit.Host/Configuration/wall-plan.example.json")));
        Assert.Empty(result.Problems);
        Assert.Equal((9, 0d, 0d), (result.Layout!.Walls.Count, result.Layout.WidthDifferenceMillimeters, result.Layout.DepthDifferenceMillimeters));
    }

    [Fact]
    public void TheExampleSpreadsheetIsEqualToTheExampleJson()
    {
        using var file = File.OpenRead(Locate("src/EngineeringBim.Revit.Host/Configuration/medidas-exemplo.xlsx"));
        var json = WallPlanConfiguration.Parse(Read("src/EngineeringBim.Revit.Host/Configuration/wall-plan.example.json"));
        Assert.Equal(JsonSerializer.Serialize(json), JsonSerializer.Serialize(WallPlanSpreadsheet.Parse(file)));
    }

    [Fact]
    public void TheBlankTemplateOnlyLacksTheMeasures()
    {
        using var file = File.OpenRead(Locate("src/EngineeringBim.Revit.Host/Configuration/medidas-modelo.xlsx"));
        var problems = Assert.Throws<InvalidOperationException>(() => WallPlanSpreadsheet.Parse(file)).Message.Split('\n')[1..];
        Assert.All(problems, problem => Assert.Matches("falta informar|informe pelo menos|preencha pelo menos|não listados", problem));
    }

    [Fact]
    public void TheMeasuresFileIsOpenedOnlyForReading()
    {
        var source = Read("src/EngineeringBim.Revit.Host/Dialogs/WallPlanFileDialog.cs");
        Assert.Contains("FileAccess.Read, FileShare.ReadWrite | FileShare.Delete", source, StringComparison.Ordinal);
    }

    private static string Read(string relativePath) => File.ReadAllText(Locate(relativePath));

    private static string Locate(string relativePath)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return Path.Combine(directory.FullName, relativePath);
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
