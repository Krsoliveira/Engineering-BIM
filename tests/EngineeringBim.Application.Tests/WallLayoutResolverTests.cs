using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallLayoutResolverTests
{
    private static WallLayout Layout(WallPlanConfiguration configuration)
    {
        var result = WallLayoutResolver.Resolve(configuration);
        Assert.Empty(result.Problems);
        return Assert.IsType<WallLayout>(result.Layout);
    }

    private static void AssertRefused(WallPlanConfiguration configuration, string expected)
    {
        var result = WallLayoutResolver.Resolve(configuration);
        Assert.Null(result.Layout);
        Assert.Contains(result.Problems, problem => problem.Contains(expected, StringComparison.Ordinal));
    }

    [Fact]
    public void ReferenceHouseClosesAndReproducesItsNetArea()
    {
        var layout = Layout(WallPlanSamples.House());
        Assert.Equal((5990d, 6990d), (layout.WidthMillimeters, layout.DepthMillimeters));
        Assert.Equal((0d, 0d), (layout.WidthDifferenceMillimeters, layout.DepthDifferenceMillimeters));
        Assert.Empty(layout.Warnings);
        Assert.Equal(10, layout.Walls.Sum(wall => wall.Openings.Count));
        // Independent measure: the plan area covered by the walls counts each corner once.
        double openings = layout.Walls.SelectMany(wall => wall.Openings).Sum(opening => opening.WidthMillimeters * opening.HeightMillimeters);
        Assert.Equal(89.842, (PlanArea(layout.Walls) / 90 * 2600 - openings) / 1e6, 3);
    }

    [Theory]
    [InlineData("C5", 2995, 45, 2995, 6945)]
    [InlineData("C7", 45, 4485, 2045, 4485)]
    [InlineData("C9", 2045, 3295, 2045, 4485)]
    public void ReferenceHouseHasTheKnownAxes(string mark, double startX, double startY, double endX, double endY)
    {
        var wall = Layout(WallPlanSamples.House()).Walls.Single(item => item.Mark == mark);
        Assert.Equal((startX, startY, endX, endY), (wall.StartX, wall.StartY, wall.EndX, wall.EndY));
    }

    [Fact]
    public void ClearDistancesHoldWithDifferentThicknessesAndOrigin()
    {
        var layout = Layout(WallPlanSamples.Room());
        Assert.Equal((3300d, 2300d), (layout.WidthMillimeters, layout.DepthMillimeters));
        Assert.Null(layout.WidthDifferenceMillimeters);
        var (left, right) = (layout.Walls.Single(wall => wall.Mark == "P3"), layout.Walls.Single(wall => wall.Mark == "P4"));
        Assert.Equal(1000, left.StartX - left.ThicknessMillimeters / 2);
        Assert.Equal(3000, right.StartX - right.ThicknessMillimeters / 2 - (left.StartX + left.ThicknessMillimeters / 2));
    }

    [Fact]
    public void ReversedEndsAndLineOrderDoNotChangeTheLayout()
    {
        var room = WallPlanSamples.Room();
        var changed = room with { VerticalLines = [.. room.VerticalLines!.Reverse()], Walls = [new("P1", "1", "B", "A"), .. room.Walls![1..]] };
        Assert.Equal(Layout(room).Walls[0] with { Openings = [] }, Layout(changed).Walls[0] with { Openings = [] });
    }

    [Fact]
    public void ReportsClosureDifferenceWithoutRefusing()
    {
        var layout = Layout(WallPlanSamples.Room() with { Checks = new(3310, null) });
        Assert.Equal(-10, layout.WidthDifferenceMillimeters);
        Assert.Null(layout.DepthDifferenceMillimeters);
    }

    [Fact]
    public void WarnsAboutAnEndThatMeetsNoWall()
    {
        var room = WallPlanSamples.Room();
        var layout = Layout(room with { Walls = room.Walls![..3] });
        Assert.Equal(2, layout.Warnings.Count);
        Assert.All(layout.Warnings, warning => Assert.Contains("linha B", warning, StringComparison.Ordinal));
    }

    [Fact]
    public void RefusesMissingGeneralDataAndListsEverything()
    {
        var result = WallLayoutResolver.Resolve(WallPlanSamples.Room() with { Origin = null, BaseLevel = " ", Phase = null, WallHeightMillimeters = null });
        Assert.Null(result.Layout);
        Assert.Equal(4, result.Problems.Count);
    }

    [Theory]
    [InlineData(0d)]
    [InlineData(-1d)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(null)]
    public void RefusesInvalidMeasures(double? value)
    {
        var room = WallPlanSamples.Room();
        AssertRefused(room with { WallHeightMillimeters = value }, "altura das paredes");
        AssertRefused(room with { WallTypes = [new("Grossa", value), new("Fina", 100)] }, "informe a espessura");
        AssertRefused(room with { VerticalLines = [new("A", "Grossa"), new("B", "Fina", "A", value)] }, "informe o vão livre");
        AssertRefused(room with { Openings = [new("J1", "P1", "A", 100, value, 1000, 0)] }, "medidas válidas");
    }

    [Fact]
    public void RefusesInconsistentLines()
    {
        var room = WallPlanSamples.Room();
        AssertRefused(room with { VerticalLines = [new("A", "Grossa"), new("B", "Fina")] }, "exatamente uma linha inicial");
        AssertRefused(room with { VerticalLines = [new("A", "Grossa"), new("B", "Fina", "1", 3000)] }, "não existe na mesma direção");
        AssertRefused(room with { VerticalLines = [new("A", "Outra"), new("B", "Fina", "A", 3000)] }, "tipo de parede não está na lista");
        AssertRefused(room with { VerticalLines = [new("A", "Grossa", null, 10), new("B", "Fina", "A", 3000)] }, "falta a linha de referência");
        AssertRefused(room with { VerticalLines = [new("A", "Grossa"), new("B", "Fina", "C", 1), new("C", "Fina", "B", 1)] }, "Referência circular");
        AssertRefused(room with { VerticalLines = [new("A", "Grossa"), new("1", "Fina", "A", 3000)] }, "Linha 1: nome repetido");
        AssertRefused(room with { WallTypes = [new("Grossa", 200), new("Fina", 100), new("a:b", 90)] }, "Revit não aceita");
    }

    [Fact]
    public void RefusesInconsistentWalls()
    {
        var room = WallPlanSamples.Room();
        AssertRefused(room with { Walls = [new("P1", "9", "A", "B")] }, "linha não encontrada");
        AssertRefused(room with { Walls = [new("P1", "1", "2", "B")] }, "linhas perpendiculares");
        AssertRefused(room with { Walls = [new("P1", "1", "A", "A")] }, "não há comprimento livre");
        AssertRefused(room with { Walls = [.. room.Walls!, new("P5", "1", "A", "B")] }, "Paredes P1 e P5: ocupam o mesmo lugar");
        AssertRefused(room with { Walls = [.. room.Walls!, new("p1", "2", "A", "B")] }, "nome repetido");
    }

    [Theory]
    [InlineData(0, 3000, 1000, 0, null)] // the whole clear length
    [InlineData(2500, 501, 1000, 0, null)] // within the tolerance of the next wall
    [InlineData(2500, 510, 1000, 0, "encontro com a parede P4")]
    [InlineData(2500, 900, 1000, 0, "sai do comprimento")]
    [InlineData(500, 800, 2100, 700, null)] // up to the top of the wall
    [InlineData(500, 800, 2100, 701, "passa da altura")]
    public void ChecksOpeningLimits(double clear, double width, double height, double sill, string? expected)
    {
        var configuration = WallPlanSamples.Room() with { Openings = [new("J1", "P1", "A", clear, width, height, sill)] };
        if (expected is null) Assert.Equal(clear + 100, Layout(configuration).Walls[0].Openings.Single().StartMillimeters);
        else AssertRefused(configuration, expected);
    }

    [Fact]
    public void RefusesOpeningsOverAnotherOpeningOrInternalWall()
    {
        var house = WallPlanSamples.House();
        AssertRefused(house with { Openings = [new("J1", "C2", "A", 500, 1000, 1000, 0), new("J2", "C2", "A", 1400, 1000, 1000, 900)] }, "vão J1");
        AssertRefused(house with { Openings = [new("J1", "C2", "A", 2500, 1000, 1000, 0)] }, "encontro com a parede C5");
        AssertRefused(house with { Openings = [new("J1", "C99", "A", 500, 1000, 1000, 0)] }, "a parede C99 não existe");
        AssertRefused(house with { Openings = [new("J1", "C2", "2", 500, 1000, 1000, 0)] }, "linha perpendicular");
        Layout(house with { Openings = [new("J1", "C2", "A", 500, 1000, 1000, 0), new("J2", "C2", "A", 500, 1000, 1000, 1000)] });
    }

    private static double PlanArea(IReadOnlyList<LayoutWall> walls)
    {
        const double half = 45;
        var boxes = walls.Select(wall => (X0: wall.StartX - half, Y0: wall.StartY - half, X1: wall.EndX + half, Y1: wall.EndY + half)).ToArray();
        var xs = boxes.SelectMany(box => new[] { box.X0, box.X1 }).Distinct().Order().ToArray();
        var ys = boxes.SelectMany(box => new[] { box.Y0, box.Y1 }).Distinct().Order().ToArray();
        return xs.Zip(xs.Skip(1)).Sum(x => ys.Zip(ys.Skip(1))
            .Where(y => boxes.Any(box => box.X0 <= x.First && box.X1 >= x.Second && box.Y0 <= y.First && box.Y1 >= y.Second))
            .Sum(y => (x.Second - x.First) * (y.Second - y.First)));
    }
}
