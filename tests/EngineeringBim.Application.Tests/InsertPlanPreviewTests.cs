using EngineeringBim.Application.Features.InsertPlanning;
using EngineeringBim.Application.Features.WallPlanning;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class InsertPlanPreviewTests
{
    private const double Level = 2600; // a base level away from the origin shows mixed elevations
    private static readonly InsertPlanItem Door = new("P1a", "Porta de abrir", "80 x 210"), Window = new("J2", "Janela de correr", "100 x 120");
    private static readonly ExistingInsertType DoorType = new("Porta de abrir", "80 x 210", true, true, 800, 2100);
    private static readonly ExistingInsertType WindowType = new("Janela de correr", "100 x 120", false, true, 1000, 1200);
    private static readonly WallPlanInventory Project = new([new("Térreo", Level)], ["Construção nova"], [], [], 0, null, new([DoorType, WindowType], []));

    private static WallPlanConfiguration House(params InsertPlanItem[] inserts) => WallPlanSamples.House() with { Inserts = inserts };

    // Reads back what the plugin would create, as the adapter does.
    private static WallPlanInventory AfterCreating(WallPlanConfiguration configuration)
    {
        var preview = WallPlanPreview.Create(configuration, Project);
        Assert.True(preview.CanApply);
        ExistingWall[] walls = [.. preview.Items.Select((item, index) => new ExistingWall(index + 1, item.Key, item.Wall.WallType, "Construção nova", item.Wall.ThicknessMillimeters,
            Level, item.Wall.HeightMillimeters, item.Wall.StartX, item.Wall.StartY, item.Wall.EndX, item.Wall.EndY, [.. preview.EmptyOpeningsOf(item.Wall)]))];
        ExistingInsert[] inserts = [.. preview.Inserts!.Items.Select((item, index) => new ExistingInsert(100 + index, item.Key,
            walls.Single(wall => wall.Key!.EndsWith("|" + item.Insert.Wall.Mark, StringComparison.Ordinal)).Id, item.Insert.Family, item.Insert.Type, "Construção nova", item.Insert.Opening))];
        return Project with { WallTypes = [new(WallPlanSamples.Block, true, 90)], Walls = walls, Inserts = Project.Inserts! with { Inserts = inserts } };
    }

    private static WallPlanInventory WithInserts(WallPlanInventory project, params ExistingInsert[] inserts) =>
        project with { Inserts = project.Inserts! with { Inserts = inserts } };

    private static InsertPreviewItem Evaluate(WallPlanInventory project, params InsertPlanItem[] inserts) =>
        Assert.Single(WallPlanPreview.Create(House(inserts), project).Inserts!.Items);

    [Fact]
    public void ProposesTheDoorsAndWindowsWithTheMeasuresOfTheOpenings()
    {
        var preview = WallPlanPreview.Create(House(Door, Window), Project);
        Assert.True(preview.CanApply);
        Assert.Equal([("CASA-42|Térreo|P1a", true, "C2"), ("CASA-42|Térreo|J2", false, "C1")],
            preview.Inserts!.Items.Select(item => (item.Key, item.IsDoor!.Value, item.Insert.Wall.Mark)));
        Assert.All(preview.Inserts.Items, item => Assert.Equal(WallPlanAction.Create, item.Action));
        Assert.Equal((940d, 1000d, 1200d, 1200d), preview.Inserts.Items[1].Insert.Opening is var opening
            ? (opening.StartMillimeters, opening.WidthMillimeters, opening.HeightMillimeters, opening.SillMillimeters) : default);
        Assert.Equal(8, preview.Items.Sum(item => preview.EmptyOpeningsOf(item.Wall).Count()));
    }

    [Fact]
    public void AsksToReviewTheSideOnlyWhenSomethingIsCreated()
    {
        Assert.Contains("(2)", Assert.Single(WallPlanPreview.Create(House(Door, Window), Project).Inserts!.Warnings), StringComparison.Ordinal);
        Assert.Empty(WallPlanPreview.Create(House(Door), AfterCreating(House(Door))).Inserts!.Warnings);
        Assert.Empty(WallPlanPreview.Create(House(), Project).Inserts!.Warnings);
    }

    [Fact]
    public void RepeatingReusesEverything()
    {
        var preview = WallPlanPreview.Create(House(Door, Window), AfterCreating(House(Door, Window)));
        Assert.True(preview.IsAlreadyInTheModel);
        Assert.Equal([100L, 101L], preview.Inserts!.Items.Select(item => item.ExistingId));
    }

    [Fact]
    public void AMissingDoorKeepsTheFileOutOfTheModel()
    {
        var preview = WallPlanPreview.Create(House(Door, Window), WithInserts(AfterCreating(House(Door, Window))));
        Assert.True(preview.CanApply);
        Assert.False(preview.IsAlreadyInTheModel);
        Assert.All(preview.Items, item => Assert.Equal(WallPlanAction.Reuse, item.Action));
        Assert.Equal(["C2", "C1"], WallPlanSummary.FindExistingWallsToCut(preview));
    }

    [Fact]
    public void AnEmptyOpeningAlreadyCreatedIsReportedAndNeverReplaced()
    {
        var project = AfterCreating(House());
        var preview = WallPlanPreview.Create(House(Door), project);
        Assert.False(preview.CanApply);
        Assert.All(preview.Items, item => Assert.Equal(WallPlanAction.Reuse, item.Action));
        Assert.StartsWith("O vão já existe, vazio.", Assert.Single(preview.Inserts!.Items).Explanation, StringComparison.Ordinal);

        // After the user deletes only that opening, the door goes in the same wall.
        var cleared = project with { Walls = [.. project.Walls.Select(wall => wall with { Openings = [.. wall.Openings.Where(opening => opening.Mark != "P1a")] })] };
        Assert.Equal(WallPlanAction.Create, Evaluate(cleared, Door).Action);
        Assert.True(WallPlanPreview.Create(House(Door), cleared).CanApply);
    }

    [Fact]
    public void AnEmptyOpeningIsStillRequiredWhereThereIsNoDoorInTheFile()
    {
        var preview = WallPlanPreview.Create(House(), AfterCreating(House(Door)));
        Assert.EndsWith("vãos.", preview.Items.Single(item => item.Wall.Mark == "C2").Explanation, StringComparison.Ordinal);
        Assert.Contains("Porta ou janela P1a: está no modelo", Assert.Single(preview.Inserts!.Warnings), StringComparison.Ordinal);
        Assert.False(preview.CanApply);
    }

    [Fact]
    public void AnotherEmptyOpeningInTheWallIsStillAConflict()
    {
        var project = AfterCreating(House(Door));
        var changed = project with { Walls = [.. project.Walls.Select(wall => wall.Id == 2 ? wall with { Openings = [.. wall.Openings, new("", 80, 800, 2100, 0)] } : wall)] };
        Assert.Equal(WallPlanAction.Conflict, WallPlanPreview.Create(House(Door), changed).Items.Single(item => item.Wall.Mark == "C2").Action);
    }

    public static TheoryData<string, Func<ExistingInsert, ExistingInsert>> Changes => new()
    {
        { "parede", insert => insert with { WallId = 1 } },
        { "família ou tipo", insert => insert with { Family = "Outra" } },
        { "família ou tipo", insert => insert with { Type = "70 x 210" } },
        { "posição, medidas ou peitoril", insert => insert with { Place = null } },
        { "posição, medidas ou peitoril", insert => insert with { Place = insert.Place! with { StartMillimeters = insert.Place.StartMillimeters + 2 } } },
        { "posição, medidas ou peitoril", insert => insert with { Place = insert.Place! with { SillMillimeters = 2 } } },
        { "posição, medidas ou peitoril", insert => insert with { Place = insert.Place! with { WidthMillimeters = 802 } } },
        { "fase", insert => insert with { PhaseCreated = "Existente" } },
        { "demolição", insert => insert with { IsDemolished = true } }
    };

    [Theory]
    [MemberData(nameof(Changes), DisableDiscoveryEnumeration = true)]
    public void ReportsAManagedDoorChangedInTheModel(string expected, Func<ExistingInsert, ExistingInsert> change)
    {
        var project = AfterCreating(House(Door));
        var item = Evaluate(WithInserts(project, change(project.Inserts!.Inserts[0])), Door);
        Assert.Equal((WallPlanAction.Conflict, 100L), (item.Action, item.ExistingId));
        Assert.EndsWith($": {expected}.", item.Explanation, StringComparison.Ordinal);
    }

    [Fact]
    public void AcceptsADifferenceWithinTheTolerance()
    {
        var project = AfterCreating(House(Door));
        var insert = project.Inserts!.Inserts[0];
        Assert.Equal(WallPlanAction.Reuse, Evaluate(WithInserts(project, insert with { Place = insert.Place! with { StartMillimeters = insert.Place.StartMillimeters + 1, SillMillimeters = -1 } }), Door).Action);
    }

    [Fact]
    public void ReportsRepeatedKeys()
    {
        var project = AfterCreating(House(Door));
        var insert = project.Inserts!.Inserts[0];
        Assert.Contains("mais de uma porta", Evaluate(WithInserts(project, insert, insert with { Id = 9 }), Door).Explanation, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(500, 0, 2, false, true)] // overlaps the door
    [InlineData(874.5, 0, 2, false, false)] // only touches its side
    [InlineData(500, 2099.5, 2, false, false)] // rests on its top
    [InlineData(500, 0, 1, false, false)] // in another wall
    [InlineData(500, 0, 2, true, false)] // demolished
    public void FindsAnotherDoorInTheSamePlace(double start, double sill, long wall, bool isDemolished, bool isConflict)
    {
        var project = WithInserts(AfterCreating(House(Door)), new ExistingInsert(7, null, wall, "Outra", "Outro", "Construção nova", new("", start, 700, 400, sill), isDemolished));
        var item = Evaluate(project, Door);
        Assert.Equal(isConflict ? (WallPlanAction.Conflict, (long?)7) : (WallPlanAction.Create, null), (item.Action, item.ExistingId));
    }

    [Fact]
    public void ACopyOverAReusedDoorIsStillAConflict()
    {
        var project = AfterCreating(House(Door));
        var insert = project.Inserts!.Inserts[0];
        Assert.Equal((WallPlanAction.Conflict, 7L), Evaluate(WithInserts(project, insert, insert with { Id = 7, Key = null }), Door) is var item ? (item.Action, item.ExistingId) : default);
    }

    [Fact]
    public void ReportsATypeThatCannotBeUsed()
    {
        string Explain(params ExistingInsertType[] types)
        {
            var item = Evaluate(Project with { Inserts = new(types, []) }, Door);
            Assert.Equal(WallPlanAction.Conflict, item.Action);
            return item.Explanation;
        }
        Assert.Contains("não está carregada", Explain(WindowType), StringComparison.Ordinal);
        Assert.Contains("não tem o tipo 80 x 210", Explain(DoorType with { Type = "70 x 210" }), StringComparison.Ordinal);
        Assert.Contains("não é inserida em parede", Explain(DoorType with { IsWallHosted = false }), StringComparison.Ordinal);
        Assert.Contains("não informa largura e altura", Explain(DoorType with { WidthMillimeters = null }), StringComparison.Ordinal);
        Assert.Contains("tem 900 x 2.100 mm e o vão tem 800 x 2.100 mm", Explain(DoorType with { WidthMillimeters = 900 }), StringComparison.Ordinal);
        Assert.Contains("tem 800 x 2.098 mm", Explain(DoorType with { HeightMillimeters = 2098 }), StringComparison.Ordinal);
    }

    [Fact]
    public void NamesAreComparedWithoutCase() =>
        Assert.Equal(WallPlanAction.Create, Evaluate(Project, new InsertPlanItem("p1A", "PORTA DE ABRIR", "80 X 210")).Action);

    [Fact]
    public void RefusesAnIncompleteOrRepeatedItem()
    {
        void AssertRefused(string expected, params InsertPlanItem[] inserts)
        {
            var preview = WallPlanPreview.Create(House(inserts), Project);
            Assert.False(preview.CanApply);
            Assert.Empty(preview.Inserts!.Items);
            Assert.Contains(expected, Assert.Single(preview.Inserts.Conflicts), StringComparison.Ordinal);
        }
        AssertRefused("sem nome", Door with { Opening = " " });
        AssertRefused("o vão não existe", Door with { Opening = "P9" });
        AssertRefused("informe a família", Door with { Family = null });
        AssertRefused("informe o tipo", Door with { Type = "" });
        AssertRefused("nome repetido", Door, Door with { Opening = "p1A" });
    }

    [Fact]
    public void ReportsTheProblemsOfTheInsertsEvenWithoutALayout() =>
        Assert.Equal(2, WallPlanPreview.Create(House(Door with { Family = null }) with { Phase = null }, Project).Conflicts.Count);

    [Fact]
    public void AFileWithDoorsNeedsTheDoorsOfTheModel()
    {
        Assert.Throws<InvalidOperationException>(() => WallPlanPreview.Create(House(Door), Project with { Inserts = null }));
        Assert.Null(WallPlanPreview.Create(WallPlanSamples.House(), Project with { Inserts = null }).Inserts);
    }

    [Fact]
    public void WithoutTheLevelNothingIsCompared()
    {
        var preview = WallPlanPreview.Create(House(Door) with { BaseLevel = "Outro" }, Project);
        Assert.False(preview.CanApply);
        Assert.Empty(preview.Inserts!.Items);
    }

    [Theory]
    [InlineData(1.68, null)] // 0.8 x 2.1
    [InlineData(1.689, null)]
    [InlineData(1.7, "descontaram 1,700 m², e os vãos do arquivo somam 1,680 m²")]
    [InlineData(0, "descontaram 0,000 m²")] // a family that does not cut the wall
    public void ComparesTheAreaLostByTheWall(double cut, string? expected)
    {
        var text = WallCutCheck.Describe("C2", 10, 10 - cut, [new("P1a", 75, 800, 2100, 0)]);
        if (expected is null) Assert.Null(text);
        else Assert.Contains(expected, text, StringComparison.Ordinal);
    }

    [Fact]
    public void TheSummaryAndTheDrawingShowTheDoorsAndWindows()
    {
        var configuration = House(Door, Window);
        var preview = WallPlanPreview.Create(configuration, Project);
        var text = WallPlanSummary.Format(configuration, preview);
        Assert.Contains("9 parede(s), 8 vão(s)", text, StringComparison.Ordinal);
        Assert.Contains("Criar: 1 porta(s) e 1 janela(s) de família\nReutilizar: 0 porta(s) e janela(s)", text, StringComparison.Ordinal);
        Assert.Equal("J2 · Janela de correr: 100 x 120 · 1.000 x 1.200 mm · peitoril 1.200 mm · parede C1 · Criar", WallPlanSummary.FormatInserts(preview).Split('\n')[1]);
        Assert.Empty(WallPlanSummary.FindExistingWallsToCut(preview));

        var openings = WallPlanDrawing.Create(preview)!.Openings;
        Assert.Equal(["J2", "P1a"], openings.Where(opening => opening.Insert == WallPlanAction.Create).Select(opening => opening.Mark));
        Assert.Equal(8, openings.Count(opening => opening.Insert is null));
        Assert.Contains("nenhuma informada", WallPlanSummary.Format(House(), WallPlanPreview.Create(House(), Project)), StringComparison.Ordinal);
    }

    [Fact]
    public void ADoorInConflictBlocksTheWallsToo()
    {
        var configuration = House(Door);
        var preview = WallPlanPreview.Create(configuration, Project with { Inserts = new([], []) });
        var text = WallPlanSummary.Format(configuration, preview);
        Assert.Contains("Criar: nada enquanto houver conflitos", text, StringComparison.Ordinal);
        Assert.Contains("• Esquadria do vão P1a: A família Porta de abrir não está carregada", text, StringComparison.Ordinal);
        Assert.Equal(WallPlanAction.Conflict, WallPlanDrawing.Create(preview)!.Openings.Single(opening => opening.Mark == "P1a").Insert);
    }

    [Fact]
    public void TheErrorThatUndoesEverythingNamesTheDoor()
    {
        var project = AfterCreating(House(Door));
        var insert = project.Inserts!.Inserts[0];
        var changed = WithInserts(project, insert with { Place = insert.Place! with { SillMillimeters = 50 } });
        Assert.Equal("Esquadria do vão P1a: A porta ou janela do modelo não confere com o arquivo: posição, medidas ou peitoril.",
            WallPlanSummary.DescribeDivergence(WallPlanPreview.Create(House(Door), changed)));
    }
}
