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
    public void ShowsTheFloorsAndTheirArea()
    {
        var house = WallPlanSamples.House() with { Floors = [WallPlanSamples.Slab, WallPlanSamples.Screed] };
        var project = EmptyProject with { Floors = new([], []) };
        var text = Summary(house, project);
        Assert.Contains("Criar: 2 piso(s), 2 tipo(s) de piso\nReutilizar: 0 piso(s)\nContorno dos pisos: 41,870 m², 4 espaço(s) fechado(s).", text, StringComparison.Ordinal);
        Assert.Equal("L1 · Laje 100 mm · 100 mm · topo -30 mm · Criar", WallPlanSummary.FormatFloors(WallPlanPreview.Create(house, project)).Split('\n')[0]);
        Assert.Contains("Pisos: nenhum informado", Summary(WallPlanSamples.House(), project), StringComparison.Ordinal);
    }

    [Fact]
    public void AFloorInConflictBlocksTheWallsToo()
    {
        var house = WallPlanSamples.House() with { Floors = [WallPlanSamples.Slab] };
        var project = EmptyProject with { Floors = new([], [new(7, null, "Outro", "Construção nova", -100, 0, new(0, 0, 5990, 6990), null)]) };
        var preview = WallPlanPreview.Create(house, project);
        Assert.False(preview.CanApply);
        var text = WallPlanSummary.Format(house, preview);
        Assert.Contains("Criar: nada enquanto houver conflitos", text, StringComparison.Ordinal);
        Assert.Contains("Conflitos (1):\n• Piso L1: Já existe outro piso no mesmo lugar.", text, StringComparison.Ordinal);
        Assert.DoesNotContain("piso(s)", text, StringComparison.Ordinal);
        Assert.EndsWith("· Sem conflito", WallPlanSummary.FormatWalls(preview), StringComparison.Ordinal);
    }

    [Fact]
    public void ShowsTheProblemsOfWallsAndFloorsTogether()
    {
        var room = WallPlanSamples.Room() with { Phase = null, Floors = [WallPlanSamples.Slab with { TopOffsetMillimeters = 5 }] };
        Assert.Contains("Conflitos (2):", Summary(room), StringComparison.Ordinal);
    }

    [Fact]
    public void ListsEveryWallWithItsAction()
    {
        var lines = WallPlanSummary.FormatWalls(WallPlanPreview.Create(WallPlanSamples.Room(), EmptyProject)).Split('\n');
        Assert.Equal(4, lines.Length);
        Assert.Equal("P1 · Grossa · 3.150 mm entre eixos · 0 vão(s) · Criar", lines[0]);
    }
}
