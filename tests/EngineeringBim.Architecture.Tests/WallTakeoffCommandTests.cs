using Xunit;

namespace EngineeringBim.Architecture.Tests;

// A API do Revit só existe no aplicativo. Aqui se confere que o levantamento não toca no modelo aberto.
public sealed class WallTakeoffCommandTests
{
    [Fact]
    public void CommandIsReadOnlyAndDoesNotUseTheOpenModel()
    {
        var source = File.ReadAllText(Path.Combine(FindRoot(), "src/EngineeringBim.Revit.Host/Commands/MeasureWallsCommand.cs"));
        Assert.Contains("[Transaction(TransactionMode.ReadOnly)]", source, StringComparison.Ordinal);
        Assert.DoesNotContain("new Transaction(", source, StringComparison.Ordinal);
        Assert.DoesNotContain("commandData.", source, StringComparison.Ordinal);
    }

    private static string FindRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return directory.FullName;
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
