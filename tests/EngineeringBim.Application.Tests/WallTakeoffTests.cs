using EngineeringBim.Application.Features.WallTakeoffs;
using EngineeringBim.Domain.Quantities;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallTakeoffTests
{
    // Fictitious 5 x 3 m wall, 0.15 m thick, with a 2 x 1.5 m window: net area 12 m². Gross values are wrong on purpose.
    internal const string Sample = """
        DATA;
        #1=IFCPROJECT('p',$,'Projeto',$,$,$,$,$,#2);
        #2=IFCUNITASSIGNMENT((#3,#4,#5));
        #3=IFCSIUNIT(*,.LENGTHUNIT.,.MILLI.,.METRE.);
        #4=IFCSIUNIT(*,.AREAUNIT.,$,.SQUARE_METRE.);
        #5=IFCSIUNIT(*,.VOLUMEUNIT.,$,.CUBIC_METRE.);
        #6=IFCBUILDINGSTOREY('s',$,'T\X\E9rreo',$,$,$,$,$,.ELEMENT.,0.);
        #10=IFCWALL('w1',$,'Parede; d''\X2\00E1\X0\gua',$,$,$,$,'100',.NOTDEFINED.);
        #11=IFCWALLTYPE('t',$,'Parede b\X\E1sica:Bloco 150',$,$,$,$,'9',$,.STANDARD.);
        #12=IFCRELDEFINESBYTYPE('r1',$,$,$,(#10),#11);
        #13=IFCRELCONTAINEDINSPATIALSTRUCTURE('r2',$,$,$,(#10),#6);
        #14=IFCQUANTITYLENGTH('Width',$,$,150.,$);
        #15=IFCQUANTITYAREA('NetSideArea',$,$,12.,$);
        #16=IFCQUANTITYVOLUME('NetVolume',$,$,1.8,$);
        #17=IFCQUANTITYAREA('GrossSideArea',$,$,999.,$);
        #18=IFCQUANTITYVOLUME('GrossVolume',$,$,999.,$);
        #19=IFCELEMENTQUANTITY('q1',$,'Qto_WallBaseQuantities',$,$,(#14,#15,#16,#17,#18));
        #20=IFCRELDEFINESBYPROPERTIES('r3',$,$,$,(#10),#19);
        #30=IFCOPENINGELEMENT('o1',$,'V',$,$,$,#31,'200',.OPENING.);
        #31=IFCPRODUCTDEFINITIONSHAPE($,$,(#32));
        #32=IFCSHAPEREPRESENTATION($,'Body','SweptSolid',(#33));
        #33=IFCEXTRUDEDAREASOLID(#34,$,#37,150.);
        #34=IFCARBITRARYCLOSEDPROFILEDEF(.AREA.,$,#35);
        #35=IFCINDEXEDPOLYCURVE(#36,$,.F.);
        #36=IFCCARTESIANPOINTLIST2D(((0.,0.),(1500.,0.),(1500.,2000.),(0.,2000.),(0.,0.)));
        #37=IFCDIRECTION((0.,0.,1.));
        #38=IFCQUANTITYLENGTH('Width',$,$,2000.,$);
        #39=IFCQUANTITYLENGTH('Height',$,$,1500.,$);
        #40=IFCQUANTITYLENGTH('Depth',$,$,150.,$);
        #41=IFCELEMENTQUANTITY('q2',$,'Qto_OpeningElementBaseQuantities',$,$,(#38,#39,#40));
        #42=IFCRELDEFINESBYPROPERTIES('r4',$,$,$,(#30),#41);
        #43=IFCRELVOIDSELEMENT('r5',$,$,$,#10,#30);
        ENDSEC;
        """;
    private const string TypeName = "Parede básica:Bloco 150";

    private static string Change(string before, string after)
    {
        Assert.Contains(before, Sample, StringComparison.Ordinal);
        return Sample.Replace(before, after, StringComparison.Ordinal);
    }

    private static WallQuantities Single(string step) => Assert.Single(IfcWallReader.Read(step));

    private static WallClassification Rules(string category, string name = TypeName) => new(1, "P", [new(name, category)]);

    [Fact]
    public void ReadsTheWallItsTypeStoreyAndOpeningAboveTwoSquareMeters()
    {
        var wall = Single(Sample);
        Assert.Equal(("w1", "100", TypeName, "Térreo"), (wall.GlobalId, wall.Tag, wall.TypeName, wall.Storey));
        Assert.Equal(150, wall.ThicknessMillimeters!.Value, 9);
        Assert.Null(wall.PendingReason);
        var opening = Assert.Single(wall.Openings);
        Assert.Equal((2000d, 1500d, 3d), (opening.WidthMillimeters, opening.HeightMillimeters, opening.AreaSquareMeters));
        var takeoff = WallTakeoff.Build([wall], Rules("alvenaria"));
        Assert.Equal(12, takeoff.MasonryNetAreaSquareMeters, 9);
        Assert.Equal(3, Assert.Single(takeoff.Subtotals).OpeningAreaSquareMeters, 9);
    }

    [Fact]
    public void ConvertsLengthsDeclaredInMeters()
    {
        var step = Change(".MILLI.", "$").Replace(",150.", ",0.15").Replace("2000.", "2.").Replace("1500.", "1.5");
        var wall = Single(step);
        Assert.Equal(150, wall.ThicknessMillimeters!.Value, 9);
        Assert.Equal(3, Assert.Single(wall.Openings).AreaSquareMeters!.Value, 9);
        Assert.Equal(12, WallTakeoff.Build([wall], Rules("alvenaria")).MasonryNetAreaSquareMeters, 9);
    }

    [Theory]
    [InlineData("#15,", "")] // no NetSideArea: gross must not replace it
    [InlineData("#16,", "")]
    [InlineData("(#14,", "(")]
    [InlineData("'NetSideArea',$,$", "'NetSideArea',$,#4")] // explicit unit
    [InlineData("'Qto_WallBaseQuantities'", "'Outro'")]
    [InlineData("'GrossSideArea'", "'NetSideArea'")] // repeated quantity
    [InlineData("(#10),#19);", "(#10),#19);#21=IFCRELDEFINESBYPROPERTIES('r6',$,$,$,(#10),#19);")]
    [InlineData("(#10),#19);", "(#10),#19);#21=IFCRELAGGREGATES('r6',$,$,$,#10,(#30));")]
    public void WallWithoutReliableDataStaysOutOfTheTotal(string before, string after)
    {
        var wall = Single(Change(before, after));
        Assert.NotNull(wall.PendingReason);
        var takeoff = WallTakeoff.Build([wall], Rules("alvenaria"));
        Assert.Equal(WallAreaStatus.Incomplete, Assert.Single(takeoff.Lines).Check.Status);
        Assert.Equal(0, takeoff.MasonryNetAreaSquareMeters);
        Assert.Equal(1, takeoff.Subtotals.Sum(s => s.WallsForReview));
    }

    [Fact]
    public void DivergentWallIsFlaggedAndStaysOutOfTheTotal()
    {
        var takeoff = WallTakeoff.Build(IfcWallReader.Read(Change("1.8,$", "1.7,$")), Rules("alvenaria"));
        Assert.Equal(WallAreaStatus.Divergent, Assert.Single(takeoff.Lines).Check.Status);
        Assert.Equal(0, takeoff.MasonryNetAreaSquareMeters);
    }

    [Theory]
    [InlineData("(1500.,2000.),(0.,2000.)", "(2700.,1600.),(1200.,1600.)")] // skewed, sides still 1500 x 2000
    [InlineData("(1500.,2000.),(0.,2000.)", "(1500.,2000.)")] // triangle
    [InlineData("(#36,$,.F.)", "(#36,(IFCARCINDEX((1,2,3))),.F.)")]
    [InlineData("#33=IFCEXTRUDEDAREASOLID", "#33=IFCPOLYGONALFACESET")]
    [InlineData("(0.,0.,1.)", "(0.,1.,1.)")]
    [InlineData("'Width',$,$,2000.", "'Width',$,$,1900.")]
    [InlineData("'Depth',$,$,150.", "'Depth',$,$,50.")]
    [InlineData("#38,", "")]
    [InlineData("$,#31,'200'", "$,$,'200'")]
    public void UnverifiedOpeningIsPendingAndDoesNotChangeTheNetArea(string before, string after)
    {
        var wall = Single(Change(before, after));
        var opening = Assert.Single(wall.Openings);
        Assert.NotNull(opening.PendingReason);
        Assert.Null(opening.AreaSquareMeters);
        Assert.Equal(12, WallTakeoff.Build([wall], Rules("alvenaria")).MasonryNetAreaSquareMeters, 9);
    }

    [Fact]
    public void NicheThatDoesNotCrossTheWallIsNotMeasuredAsAnOpening()
    {
        var step = Change("'Depth',$,$,150.", "'Depth',$,$,50.").Replace("#37,150.)", "#37,50.)", StringComparison.Ordinal);
        Assert.Equal("O vão não atravessa a parede.", Assert.Single(Single(step).Openings).PendingReason);
    }

    [Theory]
    [InlineData("separado", TypeName, "separado")]
    [InlineData("fora", TypeName, "fora")]
    [InlineData("alvenaria", "Outro tipo", "não classificado")]
    public void OnlyMasonryEntersTheTotal(string category, string name, string expected)
    {
        var takeoff = WallTakeoff.Build(IfcWallReader.Read(Sample), Rules(category, name));
        var subtotal = Assert.Single(takeoff.Subtotals);
        Assert.Equal((expected, 12d), (subtotal.Category, subtotal.NetAreaSquareMeters));
        Assert.Equal(0, takeoff.MasonryNetAreaSquareMeters);
    }

    [Fact]
    public void SeparatesTheSameTypeByThickness()
    {
        var wall = Single(Sample);
        var takeoff = WallTakeoff.Build([wall, wall with { ThicknessMillimeters = 200, NetVolumeCubicMeters = 2.4 }], Rules("alvenaria"));
        Assert.Equal([150d, 200d], takeoff.Subtotals.Select(s => s.ThicknessMillimeters!.Value));
        Assert.Equal(24, takeoff.MasonryNetAreaSquareMeters, 9);
    }

    // Phase set written by the exporter, on the same wall. The names are the ones of the file, never "existing" or "new".
    private static string WithPhase(string properties, string references) =>
        Change("ENDSEC;", properties + $"#62=IFCPROPERTYSET('f',$,'EBIM_Fase',$,({references}));"
            + "#63=IFCRELDEFINESBYPROPERTIES('r7',$,$,$,(#10),#62);\nENDSEC;");

    private static string Label(int id, string name, string value) => $"#{id}=IFCPROPERTYSINGLEVALUE('{name}',$,{value},$);";

    [Fact]
    public void ReadsTheCreationAndDemolitionPhases()
    {
        var step = WithPhase(Label(60, "FaseCriacao", @"IFCLABEL('Constru\X\E7\X\E3o; =1 d''\X2\00E1\X0\gua')") + Label(61, "FaseDemolicao", "IFCLABEL('Etapa (2)')"), "#60,#61");
        Assert.Equal(new WallPhase("Construção; =1 d'água", "Etapa (2)", null), Single(step).Phase);
        Assert.Equal(WallPhaseStatus.Informed, Single(step).Phase.Status);
    }

    [Fact]
    public void WallWithoutThePhaseSetIsMeasuredAsNotInformed()
    {
        var takeoff = WallTakeoff.Build(IfcWallReader.Read(Sample), Rules("alvenaria"));
        Assert.Equal((WallPhaseStatus.NotInformed, null, 12d),
            (takeoff.Subtotals[0].PhaseStatus, takeoff.Subtotals[0].CreatedPhase, takeoff.MasonryNetAreaSquareMeters));
    }

    public static TheoryData<string, string> UnreliablePhases => new()
    {
        { Label(60, "FaseCriacao", "IFCLABEL('A')") + Label(61, "FaseCriacao", "IFCLABEL('B')"), "#60,#61" }, // contradictory
        { Label(60, "FaseDemolicao", "IFCLABEL('A')"), "#60" }, // demolition without creation
        { Label(60, "FaseCriacao", "$"), "#60" },
        { Label(60, "FaseCriacao", "IFCLABEL(' ')"), "#60" },
        { Label(60, "FaseCriacao", "IFCREAL(1.)"), "#60" },
        { Label(60, "FaseCriacao", "IFCLABEL('A')") + "#64=IFCRELDEFINESBYPROPERTIES('r8',$,$,$,(#10),#62);", "#60" }
    };

    [Theory]
    [MemberData(nameof(UnreliablePhases))]
    public void UnreliablePhaseIsPendingAndTheAreaIsStillMeasured(string properties, string references)
    {
        var wall = Single(WithPhase(properties, references));
        Assert.Equal(WallPhaseStatus.Pending, wall.Phase.Status);
        var takeoff = WallTakeoff.Build([wall], Rules("alvenaria"));
        Assert.Equal(12, takeoff.MasonryNetAreaSquareMeters, 9);
        Assert.Equal(WallPhaseStatus.Pending, Assert.Single(takeoff.Subtotals).PhaseStatus);
    }

    [Fact]
    public void SeparatesTheSameTypeByCreationPhaseWithoutChangingTheTotal()
    {
        var wall = Single(Sample);
        var takeoff = WallTakeoff.Build([wall with { Phase = new("Nova", null, null) }, wall with { Phase = new("Antiga", "Nova", null) },
            wall with { Phase = new("Antiga", null, null) }, wall, wall with { Phase = WallPhase.Pending("x") }, wall with { Phase = WallPhase.Pending("y") }],
            Rules("alvenaria"));
        Assert.Equal(["Antiga", "Nova", null, null], takeoff.Subtotals.Select(s => s.CreatedPhase));
        Assert.Equal([24d, 12d, 12d, 24d], takeoff.Subtotals.Select(s => s.NetAreaSquareMeters));
        Assert.Equal(72, takeoff.MasonryNetAreaSquareMeters, 9);
    }

    [Fact]
    public void WallAfterACommentIsNotLost() =>
        Assert.Equal("w1", Single(Change("#10=IFCWALL(", "/* nota; */ #10=IFCWALL(")).GlobalId);

    [Theory]
    [InlineData("#10=IFCWALL(", "#10=IFCDOOR(")]
    [InlineData("ENDSEC;", "#50=IFCWALL('x")]
    [InlineData("#11=IFCWALLTYPE", "#10=IFCWALLTYPE")]
    [InlineData("(#10),#11", "(#10),#99")]
    [InlineData(".CUBIC_METRE.", ".GRAM.")]
    [InlineData(",12.,$", ",abc,$")]
    public void RejectsAnUnusableIfc(string before, string after) =>
        Assert.Throws<InvalidDataException>(() => IfcWallReader.Read(Change(before, after)));

    [Theory]
    [InlineData("""{"schemaVersion":2,"projectCode":"P","wallTypes":[{"name":"A","category":"fora"}]}""")]
    [InlineData("""{"schemaVersion":1,"projectCode":" ","wallTypes":[{"name":"A","category":"fora"}]}""")]
    [InlineData("""{"schemaVersion":1,"projectCode":"P","wallTypes":[]}""")]
    [InlineData("""{"schemaVersion":1,"projectCode":"P","wallTypes":[{"name":"A","category":"tijolo"}]}""")]
    [InlineData("""{"schemaVersion":1,"projectCode":"P","wallTypes":[{"name":"A","category":"fora"},{"name":"A","category":"alvenaria"}]}""")]
    [InlineData("""{"schemaVersion":1,"projectCode":"P","projectCode":"Q","wallTypes":[{"name":"A","category":"fora"}]}""")]
    [InlineData("""{"schemaVersion":1,"projectCode":"P","extra":1,"wallTypes":[{"name":"A","category":"fora"}]}""")]
    [InlineData("null")]
    public void RejectsAnInvalidClassification(string json) =>
        Assert.True(Record.Exception(() => WallClassification.Parse(json)) is InvalidOperationException or System.Text.Json.JsonException);

    [Fact]
    public void PilotIfcMatchesTheAreasOfAdr028()
    {
        string? file = Environment.GetEnvironmentVariable("ENGINEERING_BIM_IFC_REGRESSION_FILE");
        if (string.IsNullOrWhiteSpace(file)) { Assert.Skip("Informe ENGINEERING_BIM_IFC_REGRESSION_FILE para medir as paredes do piloto."); return; }
        const string masonry = "Parede básica:RES-001 - Parede 150 mm", beam = "Parede básica:RES001 - Faixa visual de viga 150mm",
            closing = "Parede básica:RES001 - Fechamento superior visual 150mm";
        var takeoff = WallTakeoff.Build(IfcWallReader.Read(File.ReadAllText(file)),
            new(1, "RES-001", [new(masonry, "alvenaria"), new(beam, "fora"), new(closing, "separado")]));
        Assert.Equal(62.318, takeoff.MasonryNetAreaSquareMeters, 6);
        Assert.Equal("não informada no IFC", WallTakeoffReport.DescribePhases(takeoff));
        Assert.Equal(["alvenaria", "fora", "separado"], takeoff.Subtotals.Select(s => s.Category));
        Assert.Equal([6, 4, 2], takeoff.Subtotals.Select(s => s.MeasuredWalls));
        Assert.Equal([6.982, 0, 0], takeoff.Subtotals.Select(s => Math.Round(s.OpeningAreaSquareMeters, 6)));
        Assert.Equal([62.318, 4.04, 7.742], takeoff.Subtotals.Select(s => Math.Round(s.NetAreaSquareMeters, 3)));
        Assert.Equal(["9538", "9542"], takeoff.Lines.Where(l => l.Check.Status == WallAreaStatus.Divergent).Select(l => l.Wall.Tag));
        Assert.All(takeoff.Lines, line => Assert.DoesNotContain(line.Wall.Openings, opening => opening.PendingReason is not null));
    }
}
