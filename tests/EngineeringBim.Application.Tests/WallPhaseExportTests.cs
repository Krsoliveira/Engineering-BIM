using EngineeringBim.Application.Features.VisualExports;
using EngineeringBim.Application.Features.WallTakeoffs;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallPhaseExportTests
{
    private static ModelWall Model(string tag, string? created = "A", string? demolished = null, PhaseSituation situation = PhaseSituation.InPhase) =>
        new(tag, created, demolished, situation);

    private static IfcWallPhase InFile(string? tag, string? created = "A", string? demolished = null) =>
        new("g" + tag, tag, new(created, demolished, null));

    [Fact]
    public void DefinitionUsesTheParameterNamesShownInRevit()
    {
        Assert.Equal("PropertySet:\tEBIM_Fase\tI\tIfcWall\n\tFaseCriacao\tLabel\tFase criada\n\tFaseDemolicao\tLabel\tFase demolida\n",
            WallPhaseExport.Definition("Fase criada", "Fase demolida"));
    }

    [Theory]
    [InlineData("", "Fase demolida")]
    [InlineData("Fase\tcriada", "Fase demolida")]
    [InlineData("Fase criada", "Fase\ndemolida")]
    [InlineData("Fase", "Fase")]
    public void DefinitionRejectsUnusableNames(string created, string demolished) =>
        Assert.Throws<InvalidOperationException>(() => WallPhaseExport.Definition(created, demolished));

    [Fact]
    public void AuditCountsTheWallsLeftOutByReason()
    {
        var audit = WallPhaseExport.Check("V01", "B", [InFile("1"), InFile("2", "B")],
        [
            Model("1"), Model("2", "B"), Model("3", "A", "B", PhaseSituation.Demolished), Model("4", "B", "B", PhaseSituation.Temporary),
            Model("5", "C", null, PhaseSituation.Future), Model("6", "C", null, PhaseSituation.Future), Model("7")
        ]);
        Assert.Equal((2, 0, new PhaseOmissions(1, 1, 2)), (audit.WallsInFile, audit.WallsWithoutPhase, audit.OmittedByPhase));
        Assert.Equal(["3", "4", "5", "6"], audit.OmittedByPhaseIds);
        Assert.Equal(["7"], audit.OtherMissingIds);
        Assert.Equal("V01, fase B: 2 parede(s) no IFC. Fora pela fase: 4 (1 demolida(s), 1 temporária(s), 2 futura(s))."
            + " Fora por outro motivo, como visibilidade, recorte ou parede cortina: 1.", audit.Describe());
    }

    [Fact]
    public void WallExportedDespiteItsPhaseIsNotCountedAsOmitted() =>
        Assert.Equal(0, WallPhaseExport.Check("V01", "A", [InFile("1")], [Model("1", situation: PhaseSituation.Future)]).OmittedByPhase.Total);

    public static TheoryData<IfcWallPhase> Mismatches => new()
    {
        new IfcWallPhase("g", "1", WallPhase.NotInformed), // the exporter skipped the property and reported success
        new IfcWallPhase("g", "1", WallPhase.Pending("x")),
        InFile("1", "B"),
        InFile("1", "A", "B"),
        InFile("9"),
        InFile(null)
    };

    [Theory]
    [MemberData(nameof(Mismatches))]
    public void RejectsAFileThatDoesNotMatchTheModel(IfcWallPhase wall)
    {
        var error = Assert.Throws<InvalidDataException>(() => WallPhaseExport.Check("V02", "A", [InFile("2"), wall], [Model("1"), Model("2")]));
        Assert.Contains("1 de 2 parede(s) do IFC da vista V02", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ElementWithoutPhaseInTheModelIsAcceptedAndCounted() =>
        Assert.Equal(1, WallPhaseExport.Check("V01", "A", [new("g", "1", WallPhase.NotInformed)], [Model("1", null)]).WallsWithoutPhase);

    [Fact]
    public void ReadsThePhaseWithoutDependingOnUnitsAndAcceptsAFileWithoutWalls()
    {
        var step = WallTakeoffTests.Sample.Replace(".CUBIC_METRE.", ".GRAM.", StringComparison.Ordinal);
        Assert.Equal(new IfcWallPhase("w1", "100", WallPhase.NotInformed), Assert.Single(IfcWallPhaseReader.Read(step)));
        Assert.Empty(IfcWallPhaseReader.Read(step.Replace("#10=IFCWALL(", "#10=IFCDOOR(", StringComparison.Ordinal)));
    }
}
