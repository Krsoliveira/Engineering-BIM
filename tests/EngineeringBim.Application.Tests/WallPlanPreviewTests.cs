using System.Text.Json;
using EngineeringBim.Application.Features.FloorPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallPlanPreviewTests
{
    private static readonly WallPlanInventory EmptyProject = new([new("Térreo", 0)], ["Existente", "Construção nova"], [], []);

    private static WallPlanConfiguration RoomWithWindow() =>
        WallPlanSamples.Room() with { Openings = [new("J1", "P1", "A", 500, 1000, 1200, 1000)] };

    private static WallPlanInventory AfterCreating(WallPlanConfiguration configuration)
    {
        var walls = WallPlanPreview.Create(configuration, EmptyProject).Items.Select((item, index) => new ExistingWall(index + 1, item.Key,
            item.Wall.WallType, configuration.Phase!, item.Wall.ThicknessMillimeters, 0, item.Wall.HeightMillimeters,
            item.Wall.StartX, item.Wall.StartY, item.Wall.EndX, item.Wall.EndY, item.Wall.Openings));
        return EmptyProject with { WallTypes = [new("Grossa", true, 200), new("Fina", true, 100)], Walls = [.. walls] };
    }

    [Fact]
    public void ProposesEverythingInAnEmptyProject()
    {
        var preview = WallPlanPreview.Create(WallPlanSamples.House(), EmptyProject);
        Assert.True(preview.CanApply);
        Assert.Equal(9, preview.Items.Count(item => item.Action == WallPlanAction.Create));
        Assert.Equal(WallPlanSamples.Block, Assert.Single(preview.TypesToCreate).Name);
        Assert.Equal("CASA-42|Térreo|C1", preview.Items[0].Key);
    }

    [Fact]
    public void TheVisibleMarkSeparatesHousesWithTheSameWallCodes()
    {
        Assert.Equal("CASA-42-C1", WallPlanPreview.VisibleMarkOf("CASA-42", "C1"));
        Assert.NotEqual(WallPlanPreview.VisibleMarkOf("CASA-43", "C1"), WallPlanPreview.VisibleMarkOf("CASA-42", "C1"));
    }

    [Fact]
    public void RepeatingReusesEveryWall()
    {
        var configuration = RoomWithWindow();
        var preview = WallPlanPreview.Create(configuration, AfterCreating(configuration));
        Assert.True(preview.CanApply);
        Assert.Empty(preview.TypesToCreate);
        Assert.All(preview.Items, item => Assert.Equal(WallPlanAction.Reuse, item.Action));
    }

    [Theory]
    [InlineData("posição", 1.1, 0, 0, null, null)]
    [InlineData("altura", 0, 2, 0, null, null)]
    [InlineData("altura ou base", 0, 0, 2, null, null)]
    [InlineData("tipo", 0, 0, 0, "Outro", null)]
    [InlineData("fase", 0, 0, 0, null, "Existente")]
    public void ReportsAManagedWallChangedInTheModel(string expected, double move, double height, double baseElevation, string? type, string? phase)
    {
        var configuration = RoomWithWindow();
        var inventory = AfterCreating(configuration);
        var wall = inventory.Walls[0];
        var changed = wall with
        {
            StartX = wall.StartX + move,
            HeightMillimeters = wall.HeightMillimeters + height,
            BaseElevationMillimeters = baseElevation,
            TypeName = type ?? wall.TypeName,
            PhaseCreated = phase ?? wall.PhaseCreated
        };
        var preview = WallPlanPreview.Create(configuration, inventory with { Walls = [changed, .. inventory.Walls.Skip(1)] });
        Assert.False(preview.CanApply);
        Assert.Equal(WallPlanAction.Conflict, preview.Items[0].Action);
        Assert.Contains(expected, preview.Items[0].Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsChangedOpeningsAndRepeatedMarks()
    {
        var configuration = RoomWithWindow();
        var inventory = AfterCreating(configuration);
        var withoutWindow = inventory with { Walls = [inventory.Walls[0] with { Openings = [] }, .. inventory.Walls.Skip(1)] };
        Assert.Contains("vãos", WallPlanPreview.Create(configuration, withoutWindow).Items[0].Explanation, StringComparison.Ordinal);
        Assert.False(WallPlanPreview.Create(WallPlanSamples.Room(), inventory).CanApply);
        var copied = inventory with { Walls = [.. inventory.Walls, inventory.Walls[0] with { Id = 99 }] };
        Assert.Contains("mais de uma parede", WallPlanPreview.Create(configuration, copied).Items[0].Explanation, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(1200, 600, 4000, 600, 0, true)] // over P1
    [InlineData(1200, 749, 4000, 749, 0, false)] // face to face, within the tolerance
    [InlineData(1200, 740, 4000, 740, 0, true)] // inside the band of P1
    [InlineData(2500, 600, 2500, 2500, 0, false)] // perpendicular wall meeting P1
    [InlineData(1200, 600, 4000, 600, 2800, false)] // upper floor
    [InlineData(4250, 600, 9000, 600, 0, false)] // continues P1
    public void FindsAnotherWallInTheSamePlace(double startX, double startY, double endX, double endY, double baseElevation, bool isConflict)
    {
        var other = new ExistingWall(7, null, "Existente 100", "Existente", 100, baseElevation, 2800, startX, startY, endX, endY, []);
        var preview = WallPlanPreview.Create(WallPlanSamples.Room(), EmptyProject with { Walls = [other] });
        Assert.Equal(!isConflict, preview.CanApply);
        Assert.Equal(isConflict ? 7L : null, preview.Items[0].ExistingId);
    }

    [Fact]
    public void ADemolishedWallFreesItsPlaceButIsNotReused()
    {
        var room = WallPlanSamples.Room();
        var inventory = AfterCreating(room);
        var demolished = inventory.Walls[0] with { IsDemolished = true };
        Assert.False(WallPlanPreview.Create(room, EmptyProject with { Walls = [demolished with { Key = null, IsDemolished = false }] }).CanApply);
        Assert.True(WallPlanPreview.Create(room, EmptyProject with { Walls = [demolished with { Key = null }] }).CanApply);
        var managed = WallPlanPreview.Create(room, inventory with { Walls = [demolished, .. inventory.Walls.Skip(1)] });
        Assert.Contains("demolição", managed.Items[0].Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public void ReportsMissingLevelPhaseAndIncompatibleTypes()
    {
        var project = new WallPlanInventory([new("Nível 1", 0)], ["Existente"], [new("grossa", true, 200.2), new("Fina", false, 100)], []);
        var preview = WallPlanPreview.Create(WallPlanSamples.Room(), project);
        Assert.False(preview.CanApply);
        Assert.Equal(4, preview.Conflicts.Count);
    }

    [Theory]
    [InlineData(0.5, true)]
    [InlineData(0.79, true)]
    [InlineData(0.8, false)]
    [InlineData(100d, false)]
    public void RefusesANewTypeThinnerThanRevitAllows(double thickness, bool isRefused)
    {
        var configuration = WallPlanSamples.Room() with { WallTypes = [new("Grossa", 200), new("Fina", thickness)] };
        var preview = WallPlanPreview.Create(configuration, EmptyProject with { MinimumTypeThicknessMillimeters = 0.79375 });
        Assert.Equal(!isRefused, preview.CanApply);
        Assert.Equal(isRefused ? ["O tipo Fina não pode ser criado: a menor espessura aceita pelo Revit é 0,8 mm."] : [], preview.Conflicts);
        Assert.Equal(isRefused ? 1 : 2, preview.TypesToCreate.Count);
    }

    [Fact]
    public void WarnsAboutAWallRemovedFromTheFile()
    {
        var room = WallPlanSamples.Room();
        var preview = WallPlanPreview.Create(room with { Walls = room.Walls![1..] }, AfterCreating(room));
        Assert.True(preview.CanApply);
        Assert.Contains(preview.Warnings, warning => warning.StartsWith("Parede P1: está no modelo", StringComparison.Ordinal));
    }

    [Fact]
    public void TheFloorsAreMeasuredFromTheBaseLevel()
    {
        var project = EmptyProject with { Levels = [new("Térreo", 1500)], Floors = new([], []) };
        var preview = WallPlanPreview.Create(WallPlanSamples.House() with { Floors = [WallPlanSamples.Slab] }, project);
        Assert.True(preview.CanApply);
        Assert.Equal(1470, Assert.Single(preview.Floors!.Items).Floor.TopElevationMillimeters);
    }

    [Fact]
    public void OnlyAFileFullyInTheModelIsConsideredCreated()
    {
        var walls = RoomWithWindow();
        var project = AfterCreating(walls) with { Floors = new([], []) };
        Assert.True(WallPlanPreview.Create(walls, project).IsAlreadyInTheModel);
        Assert.False(WallPlanPreview.Create(walls, EmptyProject).IsAlreadyInTheModel);
        Assert.False(WallPlanPreview.Create(walls, project with { Walls = [] }).IsAlreadyInTheModel);

        var configuration = walls with { Floors = [WallPlanSamples.Slab] };
        var missing = WallPlanPreview.Create(configuration, project);
        Assert.False(missing.IsAlreadyInTheModel);
        Assert.Equal("Piso L1: Novo piso proposto.", WallPlanSummary.DescribeDivergence(missing));

        var item = missing.Floors!.Items[0];
        var created = new ExistingFloor(1, item.Key, item.Floor.Type.Name, configuration.Phase!, -130, -30, new(1000, 500, 4300, 2800), missing.Floors.Outline!.Corners);
        ExistingFloorType type = new("Laje 100 mm", false, 100);
        Assert.True(WallPlanPreview.Create(configuration, project with { Floors = new([type], [created]) }).IsAlreadyInTheModel);
        Assert.False(WallPlanPreview.Create(configuration, project with { Floors = new([], [created]) }).IsAlreadyInTheModel);
        Assert.False(WallPlanPreview.Create(configuration, project with { Floors = new([type], []) }).IsAlreadyInTheModel);
    }

    [Fact]
    public void RefusesFloorsWhenTheModelFloorsWereNotRead() =>
        Assert.Throws<InvalidOperationException>(() => WallPlanPreview.Create(WallPlanSamples.House() with { Floors = [WallPlanSamples.Slab] }, EmptyProject));

    [Fact]
    public void WithoutTheLevelTheFloorsAreNotCompared()
    {
        var preview = WallPlanPreview.Create(WallPlanSamples.House() with { Floors = [WallPlanSamples.Slab] }, EmptyProject with { Levels = [], Floors = new([], []) });
        Assert.NotNull(preview.Floors!.Outline);
        Assert.Empty(preview.Floors.Items);
        Assert.False(preview.CanApply);
    }

    [Fact]
    public void InvalidMeasuresBecomeConflictsWithoutALayout()
    {
        var preview = WallPlanPreview.Create(WallPlanSamples.Room() with { Phase = null }, EmptyProject);
        Assert.False(preview.CanApply);
        Assert.Null(preview.Layout);
        Assert.Single(preview.Conflicts);
    }

    private const string Json = """
        { "schemaVersion": 1, "projectCode": "SALA", "origin": { "xMillimeters": 0, "yMillimeters": 0 },
          "baseLevel": "Térreo", "phase": "Construção nova", "wallHeightMillimeters": 2800,
          "wallTypes": [ { "name": "Fina", "thicknessMillimeters": 100 } ],
          "verticalLines": [ { "id": "A", "wallType": "Fina" }, { "id": "B", "wallType": "Fina", "from": "A", "clearMillimeters": 3000 } ],
          "horizontalLines": [ { "id": "1", "wallType": "Fina" } ],
          "walls": [ { "mark": "P1", "line": "1", "start": "A", "end": "B" } ],
          "openings": [ { "mark": "J1", "wall": "P1", "fromLine": "A", "clearMillimeters": 500, "widthMillimeters": 1000, "heightMillimeters": 1200, "sillMillimeters": 1000 } ],
          "checks": { "totalWidthMillimeters": 3200 } }
        """;

    [Fact]
    public void ReadsTheFile()
    {
        var configuration = WallPlanConfiguration.Parse(Json);
        var layout = WallPlanPreview.Create(configuration, EmptyProject).Layout!;
        Assert.Equal((0d, null), (layout.WidthDifferenceMillimeters, layout.DepthDifferenceMillimeters));
        Assert.Equal(550, Assert.Single(layout.Walls).Openings.Single().StartMillimeters);
    }

    [Fact]
    public void ReadsTheOptionalFloors()
    {
        const string floor = """{ "mark": "L1", "floorType": "Laje 100 mm", "thicknessMillimeters": 100, "outline": "Face externa das paredes", "topOffsetMillimeters": -30 }""";
        WallPlanConfiguration ParseWith(string floors) => WallPlanConfiguration.Parse(Change("\"schemaVersion\": 1", $"\"schemaVersion\": 1, \"floors\": [ {floors} ]"));
        Assert.Null(WallPlanConfiguration.Parse(Json).Floors);
        Assert.Equal(WallPlanSamples.Slab, Assert.Single(ParseWith(floor).Floors!));
        Assert.Throws<InvalidOperationException>(() => ParseWith("null"));
        Assert.Throws<JsonException>(() => ParseWith(floor.Replace("floorType", "wallType", StringComparison.Ordinal)));
    }

    [Theory]
    [InlineData("\"schemaVersion\": 1", "\"schemaVersion\": 2")]
    [InlineData("\"projectCode\": \"SALA\"", "\"projectCode\": \"SALA|1\"")]
    [InlineData("\"walls\": [ {", "\"walls\": [ null, {")]
    [InlineData("\"openings\": [ {", "\"openings\": [ null, {")]
    public void RefusesAnInvalidStructure(string original, string replacement) =>
        Assert.Throws<InvalidOperationException>(() => WallPlanConfiguration.Parse(Change(original, replacement)));

    [Theory]
    [InlineData("\"baseLevel\"", "\"baseLevle\"")]
    [InlineData("\"phase\"", "\"baseLevel\"")]
    [InlineData("2800", "\"2800\"")]
    public void RefusesUnknownRepeatedOrMistypedFields(string original, string replacement) =>
        Assert.Throws<JsonException>(() => WallPlanConfiguration.Parse(Change(original, replacement)));

    private static string Change(string original, string replacement)
    {
        Assert.Contains(original, Json, StringComparison.Ordinal);
        return Json.Replace(original, replacement, StringComparison.Ordinal);
    }
}
