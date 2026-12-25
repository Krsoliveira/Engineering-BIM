using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class FloorPlanPreviewTests
{
    private const double Level = 2600; // a base level away from the origin shows mixed elevations
    private static readonly FloorPlanItem Slab = new("L1", "Laje 100 mm", 100, FloorPlanItem.OuterFaceOfWalls, -30);
    private static readonly FloorPlanItem Screed = new("L2", "Contrapiso 30 mm", 30, FloorPlanItem.OuterFaceOfWalls, 0);
    private static readonly FloorPlanInventory Empty = new([], []);
    private static readonly PlanArea House = new(0, 0, 5990, 6990);

    private static FloorPlanPreviewResult Preview(FloorPlanItem[] floors, FloorPlanInventory? inventory = null, WallPlanConfiguration? walls = null)
    {
        var configuration = walls ?? WallPlanSamples.House();
        var layout = Assert.IsType<WallLayout>(WallLayoutResolver.Resolve(configuration).Layout);
        return FloorPlanPreview.Create(configuration, floors, layout, Level, inventory ?? Empty);
    }

    private static PlanPoint[] Corners(PlanArea area) => [new(area.Left, area.Bottom), new(area.Right, area.Bottom), new(area.Right, area.Top), new(area.Left, area.Top)];

    private static ExistingFloor Other(double bottom, double top, PlanArea area) => new(7, null, "Qualquer", "Construção nova", bottom, top, area, Corners(area));

    private static FloorPlanInventory With(params ExistingFloor[] floors) => Empty with { Floors = floors };

    private static FloorPlanInventory AfterCreating(params FloorPlanItem[] floors)
    {
        var preview = Preview(floors);
        return new([.. preview.TypesToCreate.Select(type => new ExistingFloorType(type.Name, false, type.ThicknessMillimeters))],
            [.. preview.Items.Select((item, index) => new ExistingFloor(index + 1, item.Key, item.Floor.Type.Name, "Construção nova",
                item.Floor.BottomElevationMillimeters, item.Floor.TopElevationMillimeters, House, preview.Outline!.Corners))]);
    }

    private static void AssertRefused(FloorPlanItem[] floors, string expected)
    {
        var preview = Preview(floors);
        Assert.False(preview.CanApply);
        Assert.Empty(preview.Items);
        Assert.Contains(expected, Assert.Single(preview.Conflicts), StringComparison.Ordinal);
    }

    [Fact]
    public void ProposesEveryFloorInAnEmptyProject()
    {
        var preview = Preview([Slab, Screed]);
        Assert.True(preview.CanApply);
        Assert.All(preview.Items, item => Assert.Equal(WallPlanAction.Create, item.Action));
        Assert.Equal(["CASA-42|Térreo|L1", "CASA-42|Térreo|L2"], preview.Items.Select(item => item.Key));
        Assert.Equal((2570d, 2470d), (preview.Items[0].Floor.TopElevationMillimeters, preview.Items[0].Floor.BottomElevationMillimeters));
        Assert.Equal([new("Laje 100 mm", 100), new("Contrapiso 30 mm", 30)], preview.TypesToCreate);
        Assert.Equal(41.8701, preview.Outline!.AreaSquareMeters, 9);
    }

    [Fact]
    public void WithoutFloorsNothingIsProposedOrRefused()
    {
        var house = WallPlanSamples.House();
        var preview = Preview([], walls: house with { Walls = house.Walls![..2], Openings = [] }); // walls that enclose nothing
        Assert.True(preview.CanApply);
        Assert.Null(preview.Outline);
        Assert.Empty(preview.Items);
    }

    [Fact]
    public void RepeatingReusesEveryFloor()
    {
        var preview = Preview([Slab, Screed], AfterCreating(Slab, Screed));
        Assert.True(preview.CanApply);
        Assert.Empty(preview.TypesToCreate);
        Assert.Equal([1L, 2L], preview.Items.Select(item => item.ExistingId));
        Assert.All(preview.Items, item => Assert.Equal(WallPlanAction.Reuse, item.Action));
    }

    [Fact]
    public void OnlyTheMissingFloorIsCreated() =>
        Assert.Equal([WallPlanAction.Reuse, WallPlanAction.Create], Preview([Slab, Screed], AfterCreating(Slab)).Items.Select(item => item.Action));

    [Fact]
    public void TheOutlineMayStartAtAnotherCornerAndRunTheOtherWay()
    {
        var inventory = AfterCreating(Slab);
        PlanPoint[] corners = [new(5990.5, 6990), new(5990, 0.5), new(0, 0), new(0, 6990)];
        Assert.Equal(WallPlanAction.Reuse, Assert.Single(Preview([Slab], inventory with { Floors = [inventory.Floors[0] with { Corners = corners }] }).Items).Action);
    }

    public static TheoryData<string, Func<ExistingFloor, ExistingFloor>> Changes => new()
    {
        { "contorno", floor => floor with { Corners = null } },
        { "contorno", floor => floor with { Corners = [new(0, 0), new(5992, 0), new(5992, 6990), new(0, 6990)] } },
        { "contorno", floor => floor with { Corners = [.. floor.Corners!, new(0, 3000)] } },
        { "tipo", floor => floor with { TypeName = "Outro" } },
        { "altura ou espessura", floor => floor with { TopElevationMillimeters = floor.TopElevationMillimeters + 2 } },
        { "altura ou espessura", floor => floor with { BottomElevationMillimeters = floor.BottomElevationMillimeters - 2 } },
        { "fase", floor => floor with { PhaseCreated = "Existente" } },
        { "demolição", floor => floor with { IsDemolished = true } }
    };

    [Theory]
    [MemberData(nameof(Changes), DisableDiscoveryEnumeration = true)]
    public void ReportsAManagedFloorChangedInTheModel(string expected, Func<ExistingFloor, ExistingFloor> change)
    {
        var inventory = AfterCreating(Slab);
        var item = Assert.Single(Preview([Slab], inventory with { Floors = [change(inventory.Floors[0])] }).Items);
        Assert.Equal((WallPlanAction.Conflict, 1L), (item.Action, item.ExistingId));
        Assert.EndsWith($": {expected}.", item.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsRepeatedKeys()
    {
        var inventory = AfterCreating(Slab);
        var item = Assert.Single(Preview([Slab], inventory with { Floors = [inventory.Floors[0], inventory.Floors[0] with { Id = 9 }] }).Items);
        Assert.Equal((WallPlanAction.Conflict, "Há mais de um piso com esta marca no modelo."), (item.Action, item.Explanation));
    }

    [Theory]
    [InlineData(2470, 2570, 1000, 1000, 2000, 2000, true)] // inside the house
    [InlineData(2470, 2570, 5988, 0, 9000, 6990, true)] // enters two millimeters
    [InlineData(2470, 2570, 5989.5, 0, 9000, 6990, false)] // only touches
    [InlineData(2470, 2570, -3000, 0, 0.5, 6990, false)]
    [InlineData(2470, 2570, 0, -3000, 5990, 0.5, false)]
    [InlineData(2470, 2570, 0, 6989.5, 5990, 9000, false)]
    [InlineData(2569.5, 2600, 0, 0, 5990, 6990, false)] // rests on the planned one
    [InlineData(2560, 2600, 0, 0, 5990, 6990, true)]
    [InlineData(0, 100, 0, 0, 5990, 6990, false)] // another storey
    public void FindsAnotherFloorInTheSamePlace(double bottom, double top, double left, double front, double right, double back, bool isConflict) =>
        Assert.Equal(isConflict ? WallPlanAction.Conflict : WallPlanAction.Create,
            Assert.Single(Preview([Slab], With(Other(bottom, top, new(left, front, right, back)))).Items).Action);

    [Fact]
    public void AnotherFloorOverAReusedOneIsStillAConflict()
    {
        var inventory = AfterCreating(Slab);
        var item = Assert.Single(Preview([Slab], inventory with { Floors = [.. inventory.Floors, Other(2470, 2570, House)] }).Items);
        Assert.Equal((WallPlanAction.Conflict, 7L), (item.Action, item.ExistingId));
    }

    [Fact]
    public void ADemolishedFloorFreesItsPlace() =>
        Assert.True(Preview([Slab], With(Other(2470, 2570, House) with { IsDemolished = true })).CanApply);

    [Fact]
    public void ComparesTheRealOutlineWhenThereIsOne()
    {
        // The enclosing rectangle covers the house, but the floor passes around its corner.
        PlanPoint[] around = [new(-3000, -3000), new(9000, -3000), new(9000, -100), new(-100, -100), new(-100, 9000), new(-3000, 9000)];
        var floor = Other(2470, 2570, new(-3000, -3000, 9000, 9000));
        Assert.True(Preview([Slab], With(floor with { Corners = around })).CanApply);
        Assert.False(Preview([Slab], With(floor with { Corners = null })).CanApply); // curves: the rectangle decides
    }

    [Theory]
    [InlineData(4000, 5000, 6000, 7000, false)] // in the notch of the L
    [InlineData(2500, 5000, 6000, 7000, true)]
    public void TheNotchOfAnLShapedHouseIsFree(double left, double front, double right, double back, bool isConflict)
    {
        const string block = WallPlanSamples.Block;
        var house = new WallPlanConfiguration(1, "CASA-L", new(0, 0), "Térreo", "Construção nova", 2600, [new(block, 90)],
            [new("A", block), new("B", block, "A", 2820), new("C", block, "B", 2820)], [new("1", block), new("2", block, "1", 3000), new("3", block, "2", 4000)],
            [new("P1", "1", "A", "C"), new("P2", "A", "1", "3"), new("P3", "3", "A", "B"), new("P4", "B", "1", "3"), new("P5", "2", "B", "C"), new("P6", "C", "1", "2")]);
        Assert.Equal(!isConflict, Preview([Slab], With(Other(2470, 2570, new(left, front, right, back))), house).CanApply);
    }

    [Fact]
    public void ReportsIncompatibleTypes()
    {
        var preview = Preview([Slab, Screed], new([new("LAJE 100 mm", false, 120), new("Contrapiso 30 mm", true, 30)], []));
        Assert.False(preview.CanApply);
        Assert.Equal(["O tipo de piso Laje 100 mm existe com outra espessura.", "O tipo Contrapiso 30 mm existe, mas é de laje de fundação."], preview.Conflicts);
        Assert.False(Preview([Screed], Empty with { MinimumTypeThicknessMillimeters = 40 }).CanApply);
    }

    [Fact]
    public void WarnsAboutAFloorRemovedFromTheFile()
    {
        Assert.Contains("Piso L2:", Assert.Single(Preview([Slab], AfterCreating(Slab, Screed)).Warnings), StringComparison.Ordinal);
        Assert.Contains("Piso L1:", Assert.Single(Preview([], AfterCreating(Slab)).Warnings), StringComparison.Ordinal);
    }

    [Fact]
    public void RefusesIncompleteOrInvalidFields()
    {
        AssertRefused([Slab with { Mark = " " }], "sem nome");
        AssertRefused([Slab with { FloorType = null }], "informe o tipo de piso");
        AssertRefused([Slab with { FloorType = "Laje: 100" }], "caracteres");
        AssertRefused([Slab with { ThicknessMillimeters = 0 }], "espessura");
        AssertRefused([Slab with { Outline = "Ambiente" }], "Face externa das paredes");
        AssertRefused([Slab with { TopOffsetMillimeters = null }], "informe o topo");
        AssertRefused([Slab with { TopOffsetMillimeters = double.NaN }], "informe o topo");
        AssertRefused([Slab with { TopOffsetMillimeters = 1 }], "acima do nível");
    }

    [Fact]
    public void RefusesFloorsThatContradictEachOther()
    {
        AssertRefused([Slab, Screed with { Mark = "l1" }], "nome repetido");
        AssertRefused([Slab, Screed with { FloorType = "laje 100 MM" }], "mais de uma espessura");
        AssertRefused([Slab, Screed with { TopOffsetMillimeters = -10 }], "Pisos L2 e L1: ocupam a mesma altura");
    }

    [Fact]
    public void FindsAnOverlapThatSkipsTheFloorInBetween()
    {
        FloorPlanItem[] floors = [Slab with { TopOffsetMillimeters = 0 }, new("L3", "Fino", 10, FloorPlanItem.OuterFaceOfWalls, -20), new("L4", "Médio", 90, FloorPlanItem.OuterFaceOfWalls, -50)];
        Assert.Equal(["Pisos L1 e L3: ocupam a mesma altura.", "Pisos L1 e L4: ocupam a mesma altura."], Preview(floors).Conflicts);
    }

    [Fact]
    public void ReportsTheProblemsOfTheFloorsAndOfTheWallsTogether()
    {
        var house = WallPlanSamples.House();
        var preview = Preview([Slab with { ThicknessMillimeters = null }], walls: house with { Walls = house.Walls![..2], Openings = [] });
        Assert.Equal(2, preview.Conflicts.Count);
        Assert.False(preview.CanApply);
    }
}
