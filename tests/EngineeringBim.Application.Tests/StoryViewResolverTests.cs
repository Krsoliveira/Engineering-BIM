using System.Text.Json;
using EngineeringBim.Application.Features.StoryViews;
using Xunit;
using static EngineeringBim.Application.Tests.StoryViewSamples;

namespace EngineeringBim.Application.Tests;

public sealed class StoryViewResolverTests
{
    private static PlannedStoryView Find(StoryViewKind kind, string code) =>
        StoryViewResolver.Resolve(TwoStoreys()).Views.Single(view => view.Kind == kind && view.Code == code);

    private static string OnlyProblem(StoryViewConfiguration configuration) => Assert.Single(StoryViewResolver.Resolve(configuration).Problems);

    [Theory]
    [InlineData(1, 6)]
    [InlineData(2, 8)]
    public void EachStoreyAddsItsPlanAndClip(int storeys, int expected)
    {
        var result = StoryViewResolver.Resolve(storeys == 1 ? OneStorey() : TwoStoreys());
        Assert.Empty(result.Problems);
        Assert.Empty(result.Warnings);
        Assert.Equal(expected, result.Views.Count);
        Assert.Equal(storeys, result.Views.Count(view => view.Kind == StoryViewKind.FloorPlan));
        Assert.Equal(storeys, result.Views.Count(view => view.Kind == StoryViewKind.View3D));
    }

    [Fact]
    public void PlanUsesTheAreaWithTheMarginAndTheHeightsOfTheStorey()
    {
        var plan = Find(StoryViewKind.FloorPlan, "SUP");
        Assert.Equal((-500, -800, 11500, 9200), (plan.Box.MinX, plan.Box.MinY, plan.Box.MaxX, plan.Box.MaxY));
        Assert.Equal(("Superior", 1200, 2600, 50), (plan.Level, plan.CutHeightMillimeters, plan.TopHeightMillimeters, plan.Scale));
    }

    [Fact]
    public void ClipOfTheUpperStoreyDoesNotReachTheOneBelow() =>
        Assert.Equal(new ModelBox(-500, -800, 2800, 11500, 9200, 5600), Find(StoryViewKind.View3D, "SUP").Box);

    [Fact]
    public void SectionStartsAtTheCutAndGoesToTheEndOfTheArea()
    {
        Assert.Equal(new ModelBox(-500, 3200, -500, 11500, 9200, 7000), Find(StoryViewKind.Section, "AA").Box);
        Assert.Equal(new ModelBox(-500, -800, -500, 4500, 9200, 7000), Find(StoryViewKind.Section, "BB").Box);
    }

    [Fact]
    public void ElevationStartsOutsideTheBuildingAndInsideTheCropOfThePlan()
    {
        Assert.Equal(-300, Find(StoryViewKind.Elevation, "FRENTE").Box.MinY); // building starts at 200, crop at -800
        Assert.Equal(11000, Find(StoryViewKind.Elevation, "DIREITA").Box.MaxX); // building ends at 10500, crop at 11500
    }

    [Theory]
    [InlineData("+X", LookDirection.PositiveX, 0)]
    [InlineData("-X", LookDirection.NegativeX, 11000)]
    [InlineData("+Y", LookDirection.PositiveY, -300)]
    [InlineData("-Y", LookDirection.NegativeY, 8700)]
    public void EveryDirectionPlacesTheElevationOnTheSideItLooksFrom(string text, LookDirection look, double plane)
    {
        var view = StoryViewResolver.Resolve(TwoStoreys() with { Elevations = [new("E1", "Elevação", text)] }).Views.Single(item => item.Kind == StoryViewKind.Elevation);
        double actual = look switch { LookDirection.PositiveX => view.Box.MinX, LookDirection.NegativeX => view.Box.MaxX, LookDirection.PositiveY => view.Box.MinY, _ => view.Box.MaxY };
        Assert.Equal((look, plane), (view.Look, actual));
    }

    [Fact]
    public void FloorPlansComeBeforeTheElevationsThatNeedThem()
    {
        var kinds = StoryViewResolver.Resolve(TwoStoreys()).Views.Select(view => view.Kind).ToList();
        Assert.True(kinds.LastIndexOf(StoryViewKind.FloorPlan) < kinds.IndexOf(StoryViewKind.Elevation));
    }

    [Fact]
    public void ClipThatEntersTheNextStoreyGivesAWarning()
    {
        var result = StoryViewResolver.Resolve(TwoStoreys() with { Stories = [Upper, Ground with { ClipHeightMillimeters = 3200 }] });
        Assert.Empty(result.Problems);
        Assert.Contains("Térreo passa do nível Superior", Assert.Single(result.Warnings), StringComparison.Ordinal);
    }

    [Fact]
    public void MissingMeasuresAreRefusedInsteadOfAssumed()
    {
        Assert.Contains("escala", OnlyProblem(TwoStoreys() with { Scale = null }), StringComparison.Ordinal);
        Assert.Contains("origem", OnlyProblem(OneStorey() with { Area = new(null, 0, 10000, 8000, 1000) }), StringComparison.Ordinal);
        Assert.Contains("largura", OnlyProblem(OneStorey() with { Sections = [], Area = new(0, 0, 0, 8000, 1000) }), StringComparison.Ordinal);
        Assert.Contains("margem", OnlyProblem(OneStorey() with { Area = new(0, 0, 10000, 8000, 0) }), StringComparison.Ordinal);
        Assert.Contains("heights", OnlyProblem(OneStorey() with { Heights = null }), StringComparison.Ordinal);
        Assert.Contains("heights", OnlyProblem(OneStorey() with { Heights = new(3000, 3000) }), StringComparison.Ordinal);
        Assert.Contains("cota do nível", OnlyProblem(OneStorey() with { Stories = [Ground with { ProjectElevationMillimeters = null }] }), StringComparison.Ordinal);
        Assert.Contains("altura do recorte", OnlyProblem(OneStorey() with { Stories = [Ground with { ClipHeightMillimeters = double.NaN }] }), StringComparison.Ordinal);
        Assert.Contains("altura de corte", OnlyProblem(OneStorey() with { Stories = [Ground with { CutHeightMillimeters = 2601 }] }), StringComparison.Ordinal);
        Assert.Contains("abaixo do nível", OnlyProblem(OneStorey() with { Stories = [Ground with { BelowLevelMillimeters = null }] }), StringComparison.Ordinal);
    }

    [Fact]
    public void ProblemsInTheViewsAreExplained()
    {
        Assert.Contains("dentro da área", OnlyProblem(TwoStoreys() with { Sections = [new("AA", "Corte AA", "+Y", 8000)] }), StringComparison.Ordinal);
        Assert.Contains("lookTo", OnlyProblem(TwoStoreys() with { Sections = [new("AA", "Corte AA", "norte", 10)] }), StringComparison.Ordinal);
        Assert.Contains("lookTo", OnlyProblem(TwoStoreys() with { Elevations = [new("E", "Elevação", null)] }), StringComparison.Ordinal);
        Assert.Contains("repetido em sections", OnlyProblem(TwoStoreys() with { Sections = [new("AA", "Um", "+Y", 10), new("aa", "Dois", "+Y", 20)] }), StringComparison.Ordinal);
        Assert.Contains("nome de vista Corte AA está repetido", OnlyProblem(TwoStoreys() with { Elevations = [new("E", "Corte AA", "+Y")] }), StringComparison.Ordinal);
        Assert.Contains("caracteres", OnlyProblem(TwoStoreys() with { Elevations = [new("E", "Elevação: frente", "+Y")] }), StringComparison.Ordinal);
        Assert.Contains("códigos", OnlyProblem(TwoStoreys() with { Elevations = [new("E|1", "Elevação", "+Y")] }), StringComparison.Ordinal);
        Assert.Contains("nível Térreo está repetido", OnlyProblem(TwoStoreys() with { Stories = [Ground, Upper with { Level = "Térreo" }] }), StringComparison.Ordinal);
        Assert.Contains("pelo menos uma planta", OnlyProblem(OneStorey() with { Stories = [Ground with { FloorPlanName = null }] }), StringComparison.Ordinal);
    }

    [Fact]
    public void AViewWithoutNameIsNotRequested()
    {
        var result = StoryViewResolver.Resolve(new(1, "CASA-1", "R00", 50, new(0, 0, 1000, 1000, 100),
            [new("TER", "Térreo", 0, "Planta", 1200, ClipHeightMillimeters: 2600)]));
        Assert.Equal(StoryViewKind.FloorPlan, Assert.Single(result.Views).Kind);
    }

    [Theory]
    [InlineData("""{"schemaVersion":2}""", "versão")]
    [InlineData("""{"schemaVersion":1,"projectCode":"CASA|1"}""", "Projeto")]
    [InlineData("""{"schemaVersion":1,"projectCode":"CASA"}""", "Revisão")]
    [InlineData("""{"schemaVersion":1,"projectCode":"CASA","revision":"R00"}""", "area")]
    [InlineData("""{"schemaVersion":1,"projectCode":"CASA","revision":"R00","area":{},"stories":[]}""", "pavimento")]
    [InlineData("""{"schemaVersion":1,"projectCode":"CASA","revision":"R00","area":{},"stories":[null]}""", "itens vazios")]
    public void IncompleteFilesAreRefused(string json, string expected) =>
        Assert.Contains(expected, Assert.Throws<InvalidOperationException>(() => StoryViewConfiguration.Parse(json)).Message, StringComparison.Ordinal);

    [Theory]
    [InlineData("""{"schemaVersion":1,"escala":50}""")]
    [InlineData("""{"schemaVersion":1,"schemaVersion":1}""")]
    public void UnknownAndRepeatedFieldsAreRefused(string json) =>
        Assert.ThrowsAny<JsonException>(() => StoryViewConfiguration.Parse(json));
}
