using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallPlanSummaryTests
{
    private static readonly WallPlanInventory EmptyProject = new([new("Térreo", 0)], ["Construção nova"], [], []);

    private static string Summary(WallPlanConfiguration configuration, WallPlanInventory? inventory = null) =>
        WallPlanSummary.Format(configuration, WallPlanPreview.Create(configuration, inventory ?? EmptyProject));

    [Fact]
    public void ShowsWhatWillBeCreatedWithUnits()
    {
        var text = Summary(WallPlanSamples.House());
        Assert.Contains("Largura total: 5.990 mm, confere com a informada", text, StringComparison.Ordinal);
        Assert.Contains("Criar: 9 parede(s), 10 vão(s), 1 tipo(s) de parede", text, StringComparison.Ordinal);
        Assert.Contains("Altura 2.600 mm", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Conflitos", text, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(3310d, "10 mm menor que a informada")]
    [InlineData(3290d, "10 mm maior que a informada")]
    [InlineData(3301d, "confere com a informada")]
    [InlineData(null, "sem medida para conferir")]
    public void ShowsTheClosureDifference(double? informed, string expected) =>
        Assert.Contains("Largura total: 3.300 mm, " + expected, Summary(WallPlanSamples.Room() with { Checks = new(informed, null) }), StringComparison.Ordinal);

    [Fact]
    public void ShowsInvalidMeasuresWithoutALayout()
    {
        var text = Summary(WallPlanSamples.Room() with { Phase = null });
        Assert.Contains("Conflitos (1):\n• Informe a fase das paredes.", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Criar:", text, StringComparison.Ordinal);
    }

    [Fact]
    public void SaysHowManyConflictsWereNotListed()
    {
        var walls = WallPlanPreview.Create(WallPlanSamples.House(), EmptyProject).Items.Select((item, index) => new ExistingWall(index, null, "Outro",
            "Construção nova", 90, 0, 2600, item.Wall.StartX, item.Wall.StartY, item.Wall.EndX, item.Wall.EndY, []));
        var text = Summary(WallPlanSamples.House(), EmptyProject with { Walls = [.. walls] });
        Assert.Contains("Conflitos (9):", text, StringComparison.Ordinal);
        Assert.Contains("Mais 1 não listados.", text, StringComparison.Ordinal);
    }

    [Fact]
    public void WithAConflictItDoesNotAnnounceAnyCreation()
    {
        var project = EmptyProject with { Phases = [] };
        var text = Summary(WallPlanSamples.Room(), project);
        Assert.Contains("Criar: nada enquanto houver conflitos", text, StringComparison.Ordinal);
        Assert.DoesNotContain("parede(s), ", text, StringComparison.Ordinal);
        var walls = WallPlanSummary.FormatWalls(WallPlanPreview.Create(WallPlanSamples.Room(), project)).Split('\n');
        Assert.All(walls, line => Assert.EndsWith("· Sem conflito", line, StringComparison.Ordinal));
    }

    [Fact]
    public void ListsEveryWallWithItsAction()
    {
        var lines = WallPlanSummary.FormatWalls(WallPlanPreview.Create(WallPlanSamples.Room(), EmptyProject)).Split('\n');
        Assert.Equal(4, lines.Length);
        Assert.Equal("P1 · Grossa · 3.150 mm entre eixos · 0 vão(s) · Criar", lines[0]);
    }
}
