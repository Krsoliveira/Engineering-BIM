using System.Text.Json;
using EngineeringBim.Application.Features.VisualViews;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class VisualViewPlannerTests
{
    private const string ValidJson = """
        {"schemaVersion":1,"views":[{"id":"V01","name":"V01 - Axonometrica geral"},{"id":"V02","name":"V02 - Vista superior 3D"}]}
        """;

    private static VisualViewConfiguration Configuration() => VisualViewConfiguration.Parse(ValidJson);

    [Fact]
    public void ShippedConfigurationDefinesBothViews()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (!File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) continue;
            var path = Path.Combine(directory.FullName, "src", "EngineeringBim.Revit.Host", "Configuration", "visualization-views.json");
            var configuration = VisualViewConfiguration.Parse(File.ReadAllText(path));
            Assert.Equal(["V01", "V02"], configuration.Views.Select(view => view.Id));
            return;
        }
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }


    [Fact]
    public void CreatesBothViewsWhenNoManagedViewsExist()
    {
        var plan = VisualViewPlanner.Plan(Configuration(), []);
        Assert.Equal(["V01", "V02"], plan.Select(item => item.Definition.Id));
        Assert.All(plan, item => Assert.Null(item.ExistingUniqueId));
    }

    [Fact]
    public void ReusesOnlyOwnedViewsOnSubsequentRuns()
    {
        ExistingVisualView[] existing =
        [
            new("a", "V01 - Axonometrica geral", "V01", null),
            new("b", "V02 - Vista superior 3D", "V02", null),
            new("c", "Vista manual", null, null)
        ];
        var plan = VisualViewPlanner.Plan(Configuration(), existing);
        Assert.Equal(["a", "b"], plan.Select(item => item.ExistingUniqueId));
    }

    [Fact]
    public void ManualViewWithRequestedNameIsNeverAdopted()
    {
        ExistingVisualView[] existing = [new("manual", "v01 - axonometrica geral", null, null)];
        var plan = VisualViewPlanner.Plan(Configuration(), existing);
        Assert.Null(plan[0].ExistingUniqueId);
        Assert.Equal("V01 - Axonometrica geral (Engineering BIM)", plan[0].Definition.Name);
    }

    [Fact]
    public void RenamingManagedViewCannotOverwriteAnotherView()
    {
        ExistingVisualView[] existing =
        [
            new("a", "Nome antigo", "V01", null),
            new("b", "V01 - Axonometrica geral", null, null)
        ];
        var plan = VisualViewPlanner.Plan(Configuration(), existing);
        Assert.Equal("a", plan[0].ExistingUniqueId);
        Assert.Equal("V01 - Axonometrica geral (Engineering BIM)", plan[0].Definition.Name);
    }

    [Fact]
    public void AlternativesAvoidExistingNamesAndRemainStableOnRepeatedRuns()
    {
        ExistingVisualView[] existing =
        [
            new("manual1", "V01 - Axonometrica geral", null, null),
            new("manual2", "V01 - Axonometrica geral (Engineering BIM)", null, null),
            new("manual3", "v01 - axonometrica geral (engineering bim 2)", null, null)
        ];
        var first = VisualViewPlanner.Plan(Configuration(), existing);
        Assert.Equal("V01 - Axonometrica geral (Engineering BIM 3)", first[0].Definition.Name);

        ExistingVisualView[] after =
        [
            .. existing,
            new("owned1", first[0].Definition.Name, "V01", null),
            new("owned2", first[1].Definition.Name, "V02", null)
        ];
        var second = VisualViewPlanner.Plan(Configuration(), after);
        Assert.Equal(first[0].Definition.Name, second[0].Definition.Name);
        Assert.Equal(["owned1", "owned2"], second.Select(item => item.ExistingUniqueId));
        var withoutManual = VisualViewPlanner.Plan(Configuration(), after.Where(view => view.ManagedId is not null).ToArray());
        Assert.Equal(first[0].Definition.Name, withoutManual[0].Definition.Name);
    }

    [Fact]
    public void AlternativesDoNotTakeTheOtherConfiguredName()
    {
        var configuration = new VisualViewConfiguration(1,
        [
            new("V01", "A"),
            new("V02", "A (Engineering BIM)")
        ]);
        ExistingVisualView[] existing = [new("manual", "A", null, null)];
        var plan = VisualViewPlanner.Plan(configuration, existing);
        Assert.Equal("A (Engineering BIM 2)", plan[0].Definition.Name);
        Assert.Equal("A (Engineering BIM)", plan[1].Definition.Name);
    }

    [Fact]
    public void ConfiguredNameChangeReplacesAnOldGeneratedName()
    {
        ExistingVisualView[] existing = [new("owned", "Nome antigo (Engineering BIM)", "V01", null)];
        var plan = VisualViewPlanner.Plan(Configuration(), existing);
        Assert.Equal("owned", plan[0].ExistingUniqueId);
        Assert.Equal("V01 - Axonometrica geral", plan[0].Definition.Name);
    }

    [Fact]
    public void DuplicateManagedIdentifiersAreRejected()
    {
        ExistingVisualView[] existing = [new("a", "A", "V01", null), new("b", "B", "V01", null)];
        Assert.Throws<InvalidOperationException>(() => VisualViewPlanner.Plan(Configuration(), existing));
    }

    [Fact]
    public void LockedOrTemplatedManagedViewBlocksTheWholePlan()
    {
        ExistingVisualView[] existing = [new("a", "V01 - Axonometrica geral", "V01", "Vista bloqueada.")];
        Assert.Throws<InvalidOperationException>(() => VisualViewPlanner.Plan(Configuration(), existing));
    }

    [Theory]
    [InlineData("""{"schemaVersion":2,"views":[]}""")]
    [InlineData("""{"schemaVersion":1,"views":[{"id":"V01","name":"A"},{"id":"V01","name":"B"}]}""")]
    [InlineData("""{"schemaVersion":1,"views":[{"id":"V01","name":"A"},{"id":"V02","name":"a"}]}""")]
    [InlineData("""{"schemaVersion":1,"views":[{"id":"V01","name":" A"},{"id":"V02","name":"B"}]}""")]
    [InlineData("""{"schemaVersion":1,"views":[{"id":"V01","name":"A?"},{"id":"V02","name":"B"}]}""")]
    [InlineData("""{"schemaVersion":1,"views":[{"id":"V01","name":"A"},{"id":"V03","name":"B"}]}""")]
    [InlineData("""{"schemaVersion":1,"views":[],"views":[]}""")]
    public void InvalidConfigurationIsRejected(string json)
    {
        Assert.Throws<InvalidOperationException>(() => VisualViewConfiguration.Parse(json));
    }

    [Fact]
    public void UnknownPropertiesAreRejected()
    {
        Assert.Throws<JsonException>(() => VisualViewConfiguration.Parse(
            """{"schemaVersion":1,"views":[],"unexpected":true}"""));
    }
}
