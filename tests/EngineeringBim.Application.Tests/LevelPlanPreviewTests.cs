using EngineeringBim.Application.Features.LevelInventory;
using EngineeringBim.Application.Features.LevelPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class LevelPlanPreviewTests
{
    private static LevelInfo Existing(long id, string name, double elevation, params LevelPlan[] plans) =>
        new(id, name, elevation, elevation, plans, 0, 0, 0);

    private static IReadOnlyList<LevelPlanItem> Preview(PlannedLevel[] proposed, params LevelInfo[] existing) =>
        LevelPlanPreview.Create(new LevelPlanConfiguration(1, proposed), new LevelInventory("Projeto", existing));

    [Fact]
    public void ReusesGroundAndProposesUpperFloor()
    {
        var result = Preview(
            [new("Térreo", 0, true), new("Superior", 3000, true)],
            Existing(1, "Térreo", 0, new LevelPlan("Térreo", "FloorPlan")));

        Assert.Equal(LevelPlanAction.Reuse, result[0].Action);
        Assert.Equal(1L, result[0].ExistingId);
        Assert.False(result[0].NeedsFloorPlan);
        Assert.Equal(LevelPlanAction.Create, result[1].Action);
        Assert.True(result[1].NeedsFloorPlan);
    }

    [Fact]
    public void ProposesMissingPlanForReusedLevel()
    {
        var item = Assert.Single(Preview([new("Térreo", 0, true)], Existing(1, "Térreo", 0)));
        Assert.Equal(LevelPlanAction.Reuse, item.Action);
        Assert.True(item.NeedsFloorPlan);
    }

    [Theory]
    [InlineData("Térreo", 3000)]
    [InlineData("Outro", 0)]
    [InlineData("", 0)]
    [InlineData("Nome ", 0)]
    public void ReportsConflictsWithoutChangingExistingLevels(string name, double elevation)
    {
        var item = Assert.Single(Preview([new(name, elevation, true)], Existing(1, "Térreo", 0)));
        Assert.Equal(LevelPlanAction.Conflict, item.Action);
        Assert.False(item.NeedsFloorPlan);
    }

    [Fact]
    public void RejectsMissingOrNonFiniteElevations()
    {
        var result = Preview([new("A", null, false), new("B", double.NaN, false), new("C", double.PositiveInfinity, false)]);
        Assert.All(result, item => Assert.Equal(LevelPlanAction.Conflict, item.Action));
    }

    [Fact]
    public void DetectsDuplicatesAndAmbiguousExistingLevels()
    {
        var duplicates = Preview([new("A", 0, false), new("a", 3000, false), new("B", 3000.5, false)]);
        Assert.All(duplicates, item => Assert.Equal(LevelPlanAction.Conflict, item.Action));

        var ambiguous = Assert.Single(Preview([new("A", 0, false)], Existing(1, "A", 0), Existing(2, "B", 0.5)));
        Assert.Equal(LevelPlanAction.Conflict, ambiguous.Action);
    }

    [Fact]
    public void UsesProjectElevationTolerance()
    {
        var item = Assert.Single(Preview([new("A", 1000.5, false)], Existing(1, "A", 1000)));
        Assert.Equal(LevelPlanAction.Reuse, item.Action);
    }

    [Fact]
    public void ParsesExampleAndRejectsInvalidSchema()
    {
        var configuration = LevelPlanConfiguration.Parse("""{"schemaVersion":1,"levels":[{"name":"Térreo","projectElevationMillimeters":0,"createFloorPlan":true}]}""");
        Assert.Single(configuration.Levels);
        Assert.Throws<InvalidOperationException>(() => LevelPlanConfiguration.Parse("""{"schemaVersion":2,"levels":[]}"""));
        Assert.Throws<InvalidOperationException>(() => LevelPlanConfiguration.Parse("""{"schemaVersion":1,"schemaVersion":1,"levels":[]}"""));
    }
}