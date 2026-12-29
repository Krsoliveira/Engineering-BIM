using EngineeringBim.Application.Features.StoryViews;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

// A API do Revit só existe no aplicativo. Aqui se conferem as regras do ADR-036 no código e o arquivo de exemplo.
public sealed class StoryViewCommandTests
{
    private const string Service = "src/EngineeringBim.Revit/StoryViews/RevitStoryViewService.cs";
    private const string Creator = "src/EngineeringBim.Revit/StoryViews/RevitStoryViewCreator.cs";
    private const string Command = "src/EngineeringBim.Revit.Host/Commands/CreateStoryViewsCommand.cs";

    [Fact]
    public void ViewsAreCreatedOnlyAfterTheConfirmationWithNoAsTheDefault()
    {
        var source = Read(Command);
        Assert.Contains("DefaultButton = TaskDialogResult.No", source, StringComparison.Ordinal);
        int confirmation = source.IndexOf("if (confirmation.Show() != TaskDialogResult.Yes) return Result.Cancelled;", StringComparison.Ordinal);
        Assert.InRange(confirmation, 0, source.IndexOf("service.Apply(document, configuration)", StringComparison.Ordinal));
    }

    [Fact]
    public void TheModelIsReadAgainBeforeTheCommit()
    {
        var source = Read(Service);
        int check = source.IndexOf("EnsureCreatedViewsMatchTheFile(document, configuration, plan);", StringComparison.Ordinal);
        Assert.InRange(check, source.IndexOf("CreateViews(document, plan);", StringComparison.Ordinal), source.IndexOf("transaction.Commit()", StringComparison.Ordinal));
        Assert.Equal(2, source.Split("new Transaction(").Length);
    }

    [Theory]
    [InlineData(Service)]
    [InlineData(Creator)]
    [InlineData("src/EngineeringBim.Revit/StoryViews/RevitStoryViewReader.cs")]
    public void ExistingElementsAreNeverDeletedMovedOrSaved(string file)
    {
        var source = Read(file);
        foreach (var forbidden in new[] { ".Delete(", "ElementTransformUtils", ".Save(", ".SaveAs(", "SynchronizeWithCentral" })
            Assert.DoesNotContain(forbidden, source, StringComparison.Ordinal);
    }

    // O criador só recebe vistas a criar: a vista mantida é lida para achar a planta das elevações.
    [Fact]
    public void KeptViewsNeverReachTheCodeThatChangesViews()
    {
        var source = Read(Service);
        Assert.Equal(2, source.Split("RevitStoryViewCreator.Create(").Length);
        Assert.Contains("var view = item.Action == StoryViewAction.Keep", source, StringComparison.Ordinal);
        Assert.Contains("if (item.Action == StoryViewAction.Keep) continue;", source, StringComparison.Ordinal);
    }

    // Os modelos já salvos guardam estes valores.
    [Fact]
    public void TheIdentificationSavedInTheModelsDoesNotChange()
    {
        Assert.Contains("(\"8976d3f6-9d26-4932-a8c8-95a960374998\", \"EngineeringBimManagedStoryView\", \"ViewKey\"",
            Read("src/EngineeringBim.Revit/ModelWriting/ManagedElementStorage.cs"), StringComparison.Ordinal);
        Assert.Equal(["FloorPlan", "View3D", "Section", "Elevation"], Enum.GetNames<StoryViewKind>());
    }

    [Fact]
    public void TheExampleFileIsValidForTwoStoreys()
    {
        var result = StoryViewResolver.Resolve(StoryViewConfiguration.Parse(Read("src/EngineeringBim.Revit.Host/Configuration/story-views.example.json")));
        Assert.Empty(result.Problems);
        Assert.Empty(result.Warnings);
        Assert.Equal(10, result.Views.Count);
    }

    private static string Read(string relativePath)
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return File.ReadAllText(Path.Combine(directory.FullName, relativePath));
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
