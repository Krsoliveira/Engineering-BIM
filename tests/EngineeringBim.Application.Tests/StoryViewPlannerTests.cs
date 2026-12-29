using EngineeringBim.Application.Features.StoryViews;
using Xunit;
using static EngineeringBim.Application.Tests.StoryViewSamples;

namespace EngineeringBim.Application.Tests;

public sealed class StoryViewPlannerTests
{
    private static StoryViewInventory Change(StoryViewInventory model, string name, Func<ExistingStoryView, ExistingStoryView> change) =>
        model with { Views = [.. model.Views.Select(view => view.Name == name ? change(view) : view)] };

    [Fact]
    public void AnEmptyProjectReceivesEveryView()
    {
        var plan = StoryViewPlanner.Create(TwoStoreys(), EmptyModel());
        Assert.True(plan.CanApply);
        Assert.Equal(8, plan.Items.Count);
        Assert.All(plan.Items, item => Assert.Equal(StoryViewAction.Create, item.Action));
        Assert.Equal("CASA-1|FloorPlan|TER", plan.Items[0].Key);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RepeatingTheFileCreatesNothing(bool twoStoreys)
    {
        var file = twoStoreys ? TwoStoreys() : OneStorey();
        var plan = StoryViewPlanner.Create(file, ModelWith(file));
        Assert.True(plan.IsAlreadyInTheModel);
        Assert.False(plan.HasViewsToCreate);
    }

    [Fact]
    public void AddingAStoreyKeepsTheViewsOfTheFirst()
    {
        var plan = StoryViewPlanner.Create(TwoStoreys(), ModelWith(OneStorey()));
        Assert.Equal(["Planta - Superior", "3D - Superior"], plan.Items.Where(item => item.Action == StoryViewAction.Create).Select(item => item.View.Name));
    }

    [Fact]
    public void ViewsAdjustedByThePersonAreKeptAndReported()
    {
        var model = Change(ModelWith(TwoStoreys()), "Corte AA", view => view with { Name = "Corte da escada", State = view.State! with { Scale = 25, Box = view.State.Box with { MinY = 3500 } } });
        var plan = StoryViewPlanner.Create(TwoStoreys(), model);
        var item = Assert.Single(plan.Items, item => item.Differences.Count > 0);
        Assert.Equal((StoryViewAction.Keep, "Corte da escada"), (item.Action, item.View.Name));
        Assert.Equal(["escala (arquivo 1:50, modelo 1:25)", "plano da vista (arquivo 3.200, modelo 3.500)"], item.Differences);
        Assert.True(plan.CanApply);
        Assert.False(plan.HasViewsToCreate);
        Assert.False(plan.IsAlreadyInTheModel);
    }

    [Fact]
    public void AManualViewWithTheSameNameIsNeverAdopted()
    {
        ExistingStoryView manual = new("manual", "corte aa");
        var item = StoryViewPlanner.Create(TwoStoreys(), EmptyModel() with { Views = [manual] }).Items.Single(item => item.View.Code == "AA");
        Assert.Equal((StoryViewAction.Create, "Corte AA (Engineering BIM)"), (item.Action, item.View.Name));
        Assert.True(StoryViewPlanner.Create(TwoStoreys(), ModelWith(TwoStoreys(), manual)).IsAlreadyInTheModel);
    }

    [Fact]
    public void TheAlternativeNameDoesNotTakeANameOfTheFile()
    {
        var file = TwoStoreys() with { Sections = [new("AA", "Corte", "+Y", 3000), new("BB", "Corte (Engineering BIM)", "+Y", 4000)] };
        var names = StoryViewPlanner.Create(file, EmptyModel() with { Views = [new("manual", "Corte")] }).Items
            .Where(item => item.View.Kind == StoryViewKind.Section).Select(item => item.View.Name);
        Assert.Equal(["Corte (Engineering BIM 2)", "Corte (Engineering BIM)"], names);
    }

    [Fact]
    public void LevelsThatDoNotMatchTheFileBlockEverything()
    {
        var model = EmptyModel() with { Levels = [new("Térreo", 1.5)] };
        var plan = StoryViewPlanner.Create(TwoStoreys(), model);
        Assert.False(plan.CanApply);
        Assert.Equal(["O nível Térreo está na cota 1,5 mm no projeto e 0 mm no arquivo.", "O nível Superior não existe no projeto. Use Criar níveis e plantas antes."], plan.Conflicts);
        Assert.True(StoryViewPlanner.Create(OneStorey(), EmptyModel() with { Levels = [new("Térreo", 1)] }).CanApply);
    }

    [Fact]
    public void RepeatedMarksAndMissingTypesAreConflicts()
    {
        var model = ModelWith(OneStorey());
        var copy = model.Views[0] with { UniqueId = "copia" };
        Assert.Contains("mais de uma vista", Assert.Single(StoryViewPlanner.Create(OneStorey(), model with { Views = [.. model.Views, copy] }).Conflicts), StringComparison.Ordinal);

        var types = EmptyModel().ViewTypes.Where(type => type.Key != StoryViewKind.Section).ToDictionary();
        Assert.Contains("tipo de vista para corte", Assert.Single(StoryViewPlanner.Create(OneStorey(), EmptyModel() with { ViewTypes = types }).Conflicts), StringComparison.Ordinal);
        Assert.True(StoryViewPlanner.Create(OneStorey(), model with { ViewTypes = types }).CanApply); // nothing to create
    }

    [Fact]
    public void WallsOutOfTheCropGiveAWarningWithTheirLimits()
    {
        Assert.Empty(StoryViewPlanner.Create(TwoStoreys(), EmptyModel() with { Walls = new(500, 200, 0, 10500, 8200, 6000) }).Warnings);
        var warnings = StoryViewPlanner.Create(TwoStoreys(), EmptyModel() with { Walls = new(-2000, 200, 0, 10500, 8200, 7500) }).Warnings;
        Assert.Equal(2, warnings.Count);
        Assert.Contains("X -2.000 a 10.500 mm", warnings[0], StringComparison.Ordinal);
        Assert.Contains("cota 0 a 7.500 mm", warnings[1], StringComparison.Ordinal);
    }

    [Fact]
    public void ViewsRemovedFromTheFileAreOnlyReported()
    {
        var plan = StoryViewPlanner.Create(OneStorey(), ModelWith(TwoStoreys()));
        Assert.True(plan.IsAlreadyInTheModel);
        Assert.Equal(2, plan.Warnings.Count);
        Assert.Empty(StoryViewPlanner.Create(OneStorey() with { ProjectCode = "CASA-2" }, ModelWith(TwoStoreys())).Warnings);
    }

    [Fact]
    public void EachLimitIsComparedWithOneMillimetreOfTolerance()
    {
        foreach (var view in StoryViewResolver.Resolve(TwoStoreys()).Views)
        {
            var state = StateOf(view);
            var box = state.Box;
            ModelBox Moved(double by) => new(box.MinX - by, box.MinY - by, box.MinZ - by, box.MaxX + by, box.MaxY + by, box.MaxZ + by);
            int expected = view.Kind switch { StoryViewKind.FloorPlan => 4, StoryViewKind.Elevation => 4, _ => 6 };
            Assert.Empty(StoryViewComparison.FindDifferences(view, state with { Box = Moved(0.9) }));
            // A marca da elevação pode ficar em qualquer ponto entre a edificação e o recorte, por isso não conta aqui.
            Assert.Equal(expected, StoryViewComparison.FindDifferences(view, state with { Box = Moved(1.1) }).Count);
        }
    }

    [Fact]
    public void AnElevationInsideTheBuildingIsADifference()
    {
        var view = StoryViewResolver.Resolve(TwoStoreys()).Views.Single(item => item.Code == "FRENTE");
        var state = StateOf(view);
        Assert.Empty(StoryViewComparison.FindDifferences(view, state with { Box = state.Box with { MinY = 200, MaxY = 0 } }));
        Assert.Contains("plano da vista", Assert.Single(StoryViewComparison.FindDifferences(view, state with { Box = state.Box with { MinY = 201 } })), StringComparison.Ordinal);
    }

    [Fact]
    public void OtherDifferencesAreNamed()
    {
        var plan = StoryViewResolver.Resolve(TwoStoreys()).Views[0];
        var state = StateOf(plan);
        Assert.Equal(["recorte desligado"], StoryViewComparison.FindDifferences(plan, state with { IsClipped = false }));
        Assert.Equal(["nível (arquivo Térreo, modelo Superior)"], StoryViewComparison.FindDifferences(plan, state with { Level = "Superior" }));
        Assert.Equal(["altura de corte (arquivo 1.200, modelo sem valor)"], StoryViewComparison.FindDifferences(plan, state with { CutHeightMillimeters = null }));
        Assert.Equal(["tipo de vista"], StoryViewComparison.FindDifferences(plan, state with { Kind = null }));
        Assert.Single(StoryViewComparison.FindDifferences(plan, state with { Box = state.Box with { MinX = double.NaN } }));

        var section = StoryViewResolver.Resolve(TwoStoreys()).Views.Single(item => item.Code == "AA");
        Assert.Equal(["direção"], StoryViewComparison.FindDifferences(section, StateOf(section) with { Look = LookDirection.NegativeY }));
    }

    [Fact]
    public void TheSummaryShowsTheRevisionAndEachView()
    {
        var file = TwoStoreys();
        var text = StoryViewSummary.Format(file, StoryViewPlanner.Create(file, ModelWith(OneStorey())));
        Assert.Contains("Projeto CASA-1 · Revisão R00", text, StringComparison.Ordinal);
        Assert.Contains("Corte AA — já existe", text, StringComparison.Ordinal);
        Assert.Contains("3D - Superior — criar vista 3D", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheSummaryShowsOnlyTheConflictsWhenThereAreSome()
    {
        var text = StoryViewSummary.Format(TwoStoreys(), StoryViewPlanner.Create(TwoStoreys(), EmptyModel() with { Levels = [] }));
        Assert.Contains("Nada será criado", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Corte AA", text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheDivergenceNamesTheViewAndTheValue()
    {
        var model = Change(ModelWith(TwoStoreys()), "3D - Térreo", view => view with { State = view.State! with { IsClipped = false } });
        Assert.Equal("3D - Térreo: recorte desligado.", StoryViewSummary.DescribeDivergence(StoryViewPlanner.Create(TwoStoreys(), model)));
    }
}
