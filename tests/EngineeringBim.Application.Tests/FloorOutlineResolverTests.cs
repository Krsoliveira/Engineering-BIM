using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class FloorOutlineResolverTests
{
    // Walls by their axes, 100 mm thick: the outer face is 50 mm away.
    private static LayoutWall Vertical(string mark, double x, double startY, double endY) => new(mark, "Teste", 100, 2600, x, startY, x, endY, []);
    private static LayoutWall Horizontal(string mark, double y, double startX, double endX) => new(mark, "Teste", 100, 2600, startX, y, endX, y, []);
    private static WallLayout LayoutOf(params LayoutWall[] walls) => new(walls, 0, 0, null, null, [], []);

    private static LayoutWall[] Box(string prefix, double left, double bottom, double right, double top) =>
        [Horizontal(prefix + "1", bottom, left, right), Horizontal(prefix + "2", top, left, right), Vertical(prefix + "3", left, bottom, top), Vertical(prefix + "4", right, bottom, top)];

    private static WallLayout HouseWithout(string? mark = null)
    {
        var layout = Assert.IsType<WallLayout>(WallLayoutResolver.Resolve(WallPlanSamples.House()).Layout);
        return layout with { Walls = [.. layout.Walls.Where(wall => wall.Mark != mark)] };
    }

    private static FloorOutline Outline(WallLayout layout)
    {
        var result = FloorOutlineResolver.Resolve(layout);
        Assert.Empty(result.Problems);
        return Assert.IsType<FloorOutline>(result.Outline);
    }

    private static void AssertRefused(WallLayout layout, params string[] expected)
    {
        var result = FloorOutlineResolver.Resolve(layout);
        Assert.Null(result.Outline);
        Assert.Equal(expected.Length, result.Problems.Count);
        Assert.All(expected, text => Assert.Contains(result.Problems, problem => problem.Contains(text, StringComparison.Ordinal)));
    }

    [Fact]
    public void ReferenceHouseReachesTheOuterFaceInSpiteOfItsDoors()
    {
        var outline = Outline(HouseWithout());
        Assert.Equal([new(0, 0), new(5990, 0), new(5990, 6990), new(0, 6990)], outline.Corners);
        Assert.Equal(41.8701, outline.AreaSquareMeters, 9);
        Assert.Equal(4, outline.EnclosedSpaces);
    }

    [Fact]
    public void KeepsTheOriginAndEachThickness()
    {
        var layout = Assert.IsType<WallLayout>(WallLayoutResolver.Resolve(WallPlanSamples.Room()).Layout);
        Assert.Equal([new(1000, 500), new(4300, 500), new(4300, 2800), new(1000, 2800)], Outline(layout).Corners);
    }

    [Fact]
    public void FollowsAHouseWithAnLShape()
    {
        var outline = Outline(LayoutOf(Horizontal("a", 50, 50, 5950), Vertical("b", 50, 50, 7950), Horizontal("c", 7950, 50, 2950),
            Vertical("d", 2950, 4050, 7950), Horizontal("e", 4050, 2950, 5950), Vertical("f", 5950, 50, 4050)));
        Assert.Equal([new(0, 0), new(6000, 0), new(6000, 4100), new(3000, 4100), new(3000, 8000), new(0, 8000)], outline.Corners);
        Assert.Equal(6 * 4.1 + 3 * 3.9, outline.AreaSquareMeters, 9);
    }

    [Fact]
    public void FollowsAHouseWithAUShape()
    {
        var outline = Outline(LayoutOf(Horizontal("a", 50, 50, 8950), Vertical("b", 50, 50, 5950), Horizontal("c", 5950, 50, 2950),
            Vertical("d", 2950, 3050, 5950), Horizontal("e", 3050, 2950, 6050), Vertical("f", 6050, 3050, 5950),
            Horizontal("g", 5950, 6050, 8950), Vertical("h", 8950, 50, 5950)));
        Assert.Equal(8, outline.Corners.Count);
        Assert.Equal(54 - 3 * 2.9, outline.AreaSquareMeters, 9);
    }

    [Theory]
    [InlineData("C1")]
    [InlineData("C2")]
    [InlineData("C3")]
    [InlineData("C4")]
    public void RefusesTheReferenceHouseWithoutAnOuterWall(string mark)
    {
        var result = FloorOutlineResolver.Resolve(HouseWithout(mark));
        Assert.Null(result.Outline);
        Assert.Contains("trecho de parede sem espaço fechado ao lado", result.Problems[0], StringComparison.Ordinal);
    }

    [Fact]
    public void AForgottenInnerWallIsNotNoticed() // limit accepted in ADR-032
    {
        var outline = Outline(HouseWithout("C6"));
        Assert.Equal((41.8701, 3), (Math.Round(outline.AreaSquareMeters, 9), outline.EnclosedSpaces));
    }

    [Fact]
    public void RefusesWallsThatEncloseNothing() =>
        AssertRefused(LayoutOf(Horizontal("a", 0, 0, 3000), Vertical("b", 0, 0, 3000)), "não fecham nenhum espaço");

    [Fact]
    public void RefusesSeparateBlocks() =>
        AssertRefused(LayoutOf([.. Box("a", 0, 0, 3000, 3000), .. Box("b", 6000, 0, 9000, 3000)]), "2 blocos separados");

    [Fact]
    public void NamesTheWallThatLeavesTheHouse() =>
        AssertRefused(LayoutOf([.. Box("a", 0, 0, 3000, 3000), Horizontal("Muro", 0, 3000, 8000)]), "ao lado: Muro.");

    [Fact]
    public void ReportsALooseWallAwayFromTheHouseAsAnotherBlockToo() =>
        AssertRefused(LayoutOf([.. Box("a", 0, 0, 3000, 3000), Horizontal("Muro", 5000, 0, 3000)]), "ao lado: Muro.", "2 blocos separados");

    [Fact]
    public void AWallThatEndsInsideARoomIsPartOfTheHouse() =>
        Assert.Equal(1, Outline(LayoutOf([.. Box("a", 0, 0, 3000, 3000), Vertical("Meia", 1500, 0, 1500)])).EnclosedSpaces);

    [Fact]
    public void AnInnerCourtyardIsCoveredAndCounted()
    {
        var outline = Outline(LayoutOf([.. Box("a", 0, 0, 9000, 9000), .. Box("b", 3000, 3000, 6000, 6000)]));
        Assert.Equal((4, 2), (outline.Corners.Count, outline.EnclosedSpaces));
        Assert.Equal(9.1 * 9.1, outline.AreaSquareMeters, 9);
    }

    [Fact]
    public void RefusesRoomsThatTouchOnlyAtACorner() =>
        AssertRefused(LayoutOf([.. Box("a", 0, 0, 3000, 3000), .. Box("b", 3100, 3100, 6000, 6000)]), "2 blocos separados");

    [Fact]
    public void ASpaceClosedByTwoCornersThatTouchIsEnclosed()
    {
        // Rooms a and b touch at one corner; c and d join them on the other side.
        var outline = Outline(LayoutOf([.. Box("a", 0, 0, 3000, 3000), .. Box("b", 3100, 3100, 6000, 6000), .. Box("c", 0, 6000, 6000, 8000), .. Box("d", -3000, 0, 0, 8000)]));
        Assert.Equal((6, 5), (outline.Corners.Count, outline.EnclosedSpaces));
        Assert.Equal(9.1 * 8.1 - 3 * 3.1, outline.AreaSquareMeters, 9);
    }

    [Theory]
    [InlineData(0.6, 4)] // within the tolerance the two faces are one
    [InlineData(1.5, 6)]
    public void IgnoresStepsShorterThanTheTolerance(double step, int corners)
    {
        var outline = Outline(LayoutOf(Horizontal("a", 0, 0, 6000), Horizontal("b", 3000, 0, 3000), Horizontal("c", 3000 + step, 3000, 6000),
            Vertical("d", 0, 0, 3000), Vertical("e", 3000, 0, 3000 + step), Vertical("f", 6000, 0, 3000 + step)));
        Assert.Equal(corners, outline.Corners.Count);
    }

    [Fact]
    public void GridsOfRoomsHaveTheAreaOfTheirOuterMeasures()
    {
        var random = new Random(96);
        for (int round = 0; round < 300; round++)
        {
            var x = Axes(random);
            var y = Axes(random);
            var outline = Outline(LayoutOf([.. x.Select((axis, i) => Vertical($"v{i}", axis, 0, y[^1])), .. y.Select((axis, i) => Horizontal($"h{i}", axis, 0, x[^1]))]));
            Assert.Equal((4, (x.Length - 1) * (y.Length - 1)), (outline.Corners.Count, outline.EnclosedSpaces));
            Assert.Equal((x[^1] + 100) * (y[^1] + 100) / 1e6, outline.AreaSquareMeters, 6);
        }
    }

    private static double[] Axes(Random random)
    {
        var axes = new List<double> { 0 };
        for (int i = random.Next(1, 5); i > 0; i--) axes.Add(axes[^1] + random.Next(1000, 5000));
        return [.. axes];
    }
}
