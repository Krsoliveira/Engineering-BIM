using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallPlanDrawingTests
{
    private static readonly WallPlanInventory EmptyProject = new([new("Térreo", 0)], ["Construção nova"], [], []);

    private static WallPlanDrawing Draw(WallPlanConfiguration configuration, WallPlanInventory? inventory = null) =>
        Assert.IsType<WallPlanDrawing>(WallPlanDrawing.Create(WallPlanPreview.Create(configuration, inventory ?? EmptyProject)));

    [Fact]
    public void ReferenceHouseIsDrawnWithItsOuterMeasures()
    {
        var drawing = Draw(WallPlanSamples.House());
        Assert.Equal(new PlanArea(0, 0, 5990, 6990), drawing.Bounds);
        Assert.Equal(("5.990 mm", "6.990 mm"), (drawing.WidthLabel, drawing.DepthLabel));
        Assert.Equal((9, 10, 8), (drawing.Walls.Count, drawing.Openings.Count, drawing.Lines.Count));
        Assert.All(drawing.Walls, wall => Assert.Equal(WallPlanAction.Create, wall.Action));
    }

    [Theory]
    [InlineData("C1", 0, 6900, 5990, 6990)] // corners closed at both ends
    [InlineData("C6", 2950, 3250, 5990, 3340)] // ends in the middle of C5 and C4
    [InlineData("C9", 2000, 3250, 2090, 4530)]
    public void WallsReachTheOuterFaceOfTheWallsTheyMeet(string mark, double left, double bottom, double right, double top) =>
        Assert.Equal(new PlanArea(left, bottom, right, top), Draw(WallPlanSamples.House()).Walls.Single(wall => wall.Mark == mark).Area);

    [Theory]
    [InlineData("J2", false, false, 985, 6900, 1985, 6990)]
    [InlineData("P2a", true, true, 2950, 3375, 3040, 4075)]
    public void OpeningsAreDrawnAtTheirPlace(string mark, bool isVertical, bool reachesFloor, double left, double bottom, double right, double top) =>
        Assert.Equal(new DrawnOpening(mark, isVertical, reachesFloor, new(left, bottom, right, top)),
            Draw(WallPlanSamples.House()).Openings.Single(opening => opening.Mark == mark));

    [Fact]
    public void KeepsEachThicknessAndTheOrigin()
    {
        var drawing = Draw(WallPlanSamples.Room());
        Assert.Equal(new PlanArea(1000, 500, 4300, 2800), drawing.Bounds);
        Assert.Equal((200d, 100d), (drawing.Walls.Single(wall => wall.Mark == "P3").Area.Width, drawing.Walls.Single(wall => wall.Mark == "P4").Area.Width));
    }

    [Fact]
    public void AFreeEndStopsAtTheAxisOfTheLine()
    {
        var room = WallPlanSamples.Room();
        var wall = Draw(room with { Walls = [room.Walls![0], room.Walls[2]] }).Walls.Single(item => item.Mark == "P1");
        Assert.Equal((1000d, 4250d), (wall.Area.Left, wall.Area.Right));
    }

    [Fact]
    public void TheMarkIsWrittenAwayFromTheCrossings()
    {
        var wall = Draw(WallPlanSamples.House()).Walls.Single(item => item.Mark == "C5");
        Assert.Equal((2995d, (3295d + 6945d) / 2), (wall.LabelX, wall.LabelY));
    }

    [Fact]
    public void ShowsWhichWallIsInConflict()
    {
        var occupied = new ExistingWall(7, null, "Outro", "Construção nova", 200, 0, 2800, 1100, 600, 4250, 600, []);
        var drawing = Draw(WallPlanSamples.Room(), EmptyProject with { Walls = [occupied] });
        Assert.Equal(WallPlanAction.Conflict, drawing.Walls.Single(wall => wall.Mark == "P1").Action);
        Assert.Equal(WallPlanAction.Create, drawing.Walls.Single(wall => wall.Mark == "P2").Action);
    }

    [Fact]
    public void WithoutTheLevelTheWallsAreDrawnWithoutComparison() =>
        Assert.All(Draw(WallPlanSamples.Room() with { BaseLevel = "Outro" }).Walls, wall => Assert.Null(wall.Action));

    [Fact]
    public void TheOutlineOfTheFloorsIsDrawnOnlyWhenThereAreFloors()
    {
        var project = EmptyProject with { Floors = new([], []) };
        var house = WallPlanSamples.House();
        Assert.Null(Draw(house, project).FloorOutline);
        Assert.Equal([new(0, 0), new(5990, 0), new(5990, 6990), new(0, 6990)], Draw(house with { Floors = [WallPlanSamples.Slab] }, project).FloorOutline!);
        Assert.NotNull(Draw(house with { Floors = [WallPlanSamples.Slab], BaseLevel = "Outro" }, project).FloorOutline);
        Assert.Null(Draw(house with { Floors = [WallPlanSamples.Slab], Walls = house.Walls![..2], Openings = [] }, project).FloorOutline);
    }

    [Fact]
    public void ImpossibleMeasuresHaveNoDrawing()
    {
        var room = WallPlanSamples.Room() with { Openings = [new("J1", "P1", "A", 2900, 1000, 1200, 1000)] };
        Assert.Null(WallPlanDrawing.Create(WallPlanPreview.Create(room, EmptyProject)));
    }
}
