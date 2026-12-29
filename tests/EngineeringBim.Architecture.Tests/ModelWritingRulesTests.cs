using Xunit;

namespace EngineeringBim.Architecture.Tests;

// A API do Revit só existe no aplicativo. Aqui se confere que os serviços de escrita usam as regras do ADR-027.
public sealed class ModelWritingRulesTests
{
    private const string LevelService = "EngineeringBim.Revit/LevelPlanning/RevitLevelPlanService.cs";
    private const string ViewService = "EngineeringBim.Revit/VisualViews/RevitVisualViewService.cs";
    private const string WallService = "EngineeringBim.Revit/WallPlanning/RevitWallPlanService.cs";
    private const string StoryViewService = "EngineeringBim.Revit/StoryViews/RevitStoryViewService.cs";
    private const string Adapter = "EngineeringBim.Revit/ModelWriting/RevitModelWriting.cs";

    [Theory]
    [InlineData(LevelService)]
    [InlineData(ViewService)]
    [InlineData(WallService)]
    [InlineData(StoryViewService)]
    public void WritingServicesCheckTheDocumentInThePreviewReusedByApply(string service)
    {
        var source = Read(service);
        Assert.Contains("RevitModelWriting.EnsureWritable(document);", source, StringComparison.Ordinal);
        AssertInOrder(source, "Preview(Document document", "ValidateDocument(document);",
            "Apply(Document document", "Preview(document, configuration);", "new Transaction(document");
    }

    [Theory]
    [InlineData("document.IsModifiable")]
    [InlineData("document.IsWorkshared")]
    public void AdapterReadsTheStateRequiredByTheRules(string property) =>
        Assert.Contains(property, Read(Adapter), StringComparison.Ordinal);

    [Theory]
    [InlineData(LevelService)]
    [InlineData(ViewService)]
    [InlineData(WallService)]
    [InlineData(StoryViewService)]
    public void WritingServicesConfirmTheRollbackAfterAFailure(string service) =>
        AssertInOrder(Read(service), "transaction.Commit()", "catch (Exception error)",
            "RevitModelWriting.RollBackOrWarn(transaction, error);", "throw;");

    [Fact]
    public void IncompleteRollbackTellsTheUserNotToSave() =>
        AssertInOrder(Read(Adapter), "void RollBackOrWarn(", "transaction.RollBack()",
            "status != TransactionStatus.RolledBack", "Não salve o modelo");

    [Theory]
    [InlineData("EngineeringBim.Revit.Host/Commands/ApplyLevelPlanCommand.cs")]
    [InlineData("EngineeringBim.Revit.Host/Commands/GenerateVisualViewsCommand.cs")]
    [InlineData("EngineeringBim.Revit.Host/Commands/ApplyWallPlanCommand.cs")]
    [InlineData("EngineeringBim.Revit.Host/Commands/CreateStoryViewsCommand.cs")]
    public void WritingCommandsReportWarningsAndThatTheFileWasNotSaved(string command) =>
        AssertInOrder(Read(command), "service.Apply(document, configuration);",
            "ModelWarningSummary.Format(result.Warnings)", "O arquivo não foi salvo.");

    [Theory]
    [InlineData(LevelService)]
    [InlineData(ViewService)]
    [InlineData(WallService)]
    [InlineData(StoryViewService)]
    public void WritingServicesReturnTheCollectedWarnings(string service) =>
        AssertInOrder(Read(service), "transaction.Commit()", "failures.Warnings);");

    private static void AssertInOrder(string source, params string[] fragments)
    {
        var position = 0;
        foreach (var fragment in fragments)
        {
            var found = source.IndexOf(fragment, position, StringComparison.Ordinal);
            Assert.True(found >= 0, $"Trecho ausente ou fora de ordem: {fragment}");
            position = found + fragment.Length;
        }
    }

    private static string Read(string relativePath)
    {
        var path = Path.Combine(FindRoot(), "src", relativePath);
        Assert.True(File.Exists(path), $"Arquivo ausente: {relativePath}");
        return File.ReadAllText(path);
    }

    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return directory.FullName;
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
