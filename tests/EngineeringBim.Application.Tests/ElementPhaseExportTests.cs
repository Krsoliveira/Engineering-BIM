using EngineeringBim.Application.Features.VisualExports;
using EngineeringBim.Application.Ifc;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class ElementPhaseExportTests
{
    private const string RoofAndFloor = """
        DATA;
        #1=IFCSITE('s',$,'Terreno',$,$,$,$,'900',.ELEMENT.,$,$,$,$,$);
        #2=IFCROOF('r',$,'Telhado',$,$,$,$,'300',.NOTDEFINED.);
        #3=IFCSLAB('r1',$,'\X2\00C1\X0\gua 1',$,$,$,$,'300',.ROOF.);
        #4=IFCSLAB('r2',$,'\X2\00C1\X0\gua 2',$,$,$,$,'300',.ROOF.);
        #5=IFCCOVERING('f',$,'Piso',$,$,$,$,'400',.FLOORING.);
        #6=IFCSLABTYPE('t',$,'Tipo',$,$,$,$,'901',$,.FLOOR.);
        #7=IFCFURNITURE('m',$,'Mesa',$,$,$,$,$,.TABLE.);
        #8=IFCRELAGGREGATES('a',$,$,$,#2,(#3,#4));
        ENDSEC;
        """;

    private static IReadOnlySet<string> Tags(string step = RoofAndFloor) => ElementPhaseExport.ReadTags(IfcStepDocument.Parse(step));

    private static ElementPhaseAudit Check(params ModelElement[] model) => ElementPhaseExport.Check("V01", ElementPhaseExport.Roofs, Tags(), model);

    [Fact]
    public void ReadsElementIdsAndIgnoresSpacesTypesAndElementsWithoutId() => Assert.Equal(["300", "400"], Tags().Order());

    [Fact]
    public void RoofExportedAsSeveralEntitiesCountsOnce()
    {
        var audit = Check(new ModelElement("300", PhaseSituation.InPhase));
        Assert.Equal((1, 1, 0), (audit.InModel, audit.InFile, audit.OmittedByPhase.Total));
        Assert.Empty(audit.OtherMissingIds);
    }

    [Fact]
    public void SeparatesThePhaseFromOtherReasons()
    {
        var audit = Check(new("300", PhaseSituation.InPhase), new("1", PhaseSituation.Demolished), new("2", PhaseSituation.Temporary),
            new("3", PhaseSituation.Future), new("4", PhaseSituation.Future), new("5", PhaseSituation.InPhase));
        Assert.Equal(new PhaseOmissions(1, 1, 2), audit.OmittedByPhase);
        Assert.Equal(["1", "2", "3", "4"], audit.OmittedByPhaseIds);
        Assert.Equal(["5"], audit.OtherMissingIds);
        Assert.Equal("V01, coberturas: 1 de 6 no IFC. Fora pela fase: 4 (1 demolida(s), 1 temporária(s), 2 futura(s))."
            + " Fora por outro motivo, como categoria oculta na vista ou recorte: 1.", audit.Describe());
    }

    [Fact]
    public void FloorsAreDescribedInTheMasculine() =>
        Assert.Equal("V02, pisos: 0 de 1 no IFC. Fora pela fase: 1 (1 demolido(s), 0 temporário(s), 0 futuro(s)).",
            ElementPhaseExport.Check("V02", ElementPhaseExport.Floors, Tags(), [new("1", PhaseSituation.Demolished)]).Describe());

    [Fact]
    public void RoofHiddenInTheViewIsNotReportedAsOutOfPhase()
    {
        var audit = Check(new ModelElement("5", PhaseSituation.InPhase));
        Assert.Equal(0, audit.OmittedByPhase.Total);
        Assert.Equal(["5"], audit.OtherMissingIds);
    }

    [Fact]
    public void ElementExportedDespiteItsPhaseIsNotCountedAsOmitted() =>
        Assert.Equal(0, Check(new ModelElement("300", PhaseSituation.Future)).OmittedByPhase.Total);

    [Fact]
    public void ModelWithoutTheCategoryHasNothingToReport()
    {
        var audit = Check();
        Assert.Equal((0, 0, 0), (audit.InModel, audit.InFile, audit.OmittedByPhase.Total));
    }

    [Fact]
    public void ConfirmationListsOnlyTheCategoriesOutOfPhase()
    {
        var view = View(new(0, 0, 11), new(0, 0, 0), new(0, 0, 1));
        Assert.Equal(["Paredes fora do IFC pela fase: 11 (0 demolida(s), 0 temporária(s), 11 futura(s))",
            "Pisos fora do IFC pela fase: 1 (0 demolido(s), 0 temporário(s), 1 futuro(s))"], ElementPhaseExport.DescribeOmissions(view));
        Assert.Empty(ElementPhaseExport.DescribeOmissions(View(null, null, null)));
    }

    [Fact]
    public void ViewsAreEqualAfterTheConfirmationOnlyWhenTheCountsAreTheSame()
    {
        Assert.Equal(View(new(0, 0, 1), new(0, 0, 1), new(0, 0, 1)), View(new(0, 0, 1), new(0, 0, 1), new(0, 0, 1)));
        Assert.NotEqual(View(new(0, 0, 1), new(0, 0, 1), new(0, 0, 1)), View(new(0, 0, 1), new(0, 0, 0), new(0, 0, 1)));
        Assert.NotEqual(View(new(0, 0, 1), new(0, 0, 1), new(0, 0, 1)), View(new(0, 0, 1), new(0, 0, 1), new(1, 0, 0)));
    }

    private static VisualExportView View(PhaseOmissions? walls, PhaseOmissions? roofs, PhaseOmissions? floors) =>
        new("V01", "Vista", "u", 100, "Shading", false, new(0, 0, 0), new(0, 0, 1), new(0, 1, 0), "Existente", "Mostrar tudo", walls, roofs, floors);
}
