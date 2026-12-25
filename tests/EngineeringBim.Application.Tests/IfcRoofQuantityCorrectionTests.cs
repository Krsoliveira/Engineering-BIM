using EngineeringBim.Application.Features.VisualExports;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class IfcRoofQuantityCorrectionTests
{
    private const string Sample = """
        ISO-10303-21;
        HEADER;
        FILE_SCHEMA(('IFC4'));
        ENDSEC;
        DATA;
        #1=IFCPROJECT('p',$,'Projeto; d''água',$,$,$,$,$,#2);
        #2=IFCUNITASSIGNMENT((#3,#4,#5));
        #3=IFCSIUNIT(*,.LENGTHUNIT.,.MILLI.,.METRE.);
        #4=IFCSIUNIT(*,.AREAUNIT.,$,.SQUARE_METRE.);
        #5=IFCSIUNIT(*,.VOLUMEUNIT.,$,.CUBIC_METRE.);
        #10=IFCROOF('roof',$,'Cobertura',$,$,$,$,'tag',.GABLE_ROOF.);
        #11=IFCRELAGGREGATES('rel',$,$,$,#10,(#12));
        #12=IFCSLAB('slab',$,'Água',$,$,$,#13,'any-id',.ROOF.);
        #13=IFCPRODUCTDEFINITIONSHAPE($,$,(#14));
        #14=IFCSHAPEREPRESENTATION($,'Body','SweptSolid',(#15));
        #15=IFCEXTRUDEDAREASOLID(#16,$,#19,150.);
        #16=IFCARBITRARYCLOSEDPROFILEDEF(.AREA.,$,#17);
        #17=IFCINDEXEDPOLYCURVE(#18,$,.F.);
        #18=IFCCARTESIANPOINTLIST2D(((0.,0.),(3000.,0.),(3000.,2000.),(0.,2000.),(0.,0.)));
        #19=IFCDIRECTION((0.,3.,4.));
        #20=IFCQUANTITYAREA('GrossArea',$,$,6.,$);
        #21=IFCQUANTITYAREA('NetArea',$,$,0.55741824,$);
        #22=IFCQUANTITYVOLUME('GrossVolume',$,$,0.0668901888,$);
        #23=IFCQUANTITYVOLUME('NetVolume',$,$,0.0668901888,$);
        #24=IFCELEMENTQUANTITY('q',$,'Qto_SlabBaseQuantities',$,$,(#20,#21,#22,#23));
        #25=IFCRELDEFINESBYPROPERTIES('r',$,$,$,(#12),#24);
        ENDSEC;
        END-ISO-10303-21;
        """;

    [Fact]
    public void ReconcilesObliqueExtrusionInMillimetersWithoutChangingOtherEntities()
    {
        var result = IfcRoofQuantityCorrection.Correct(Sample);
        Assert.Equal(3, result.Changes.Count);
        Assert.Equal(6, result.Changes.Single(c => c.Name == "NetArea").After, 10);
        Assert.All(result.Changes.Where(c => c.Name.EndsWith("Volume", StringComparison.Ordinal)), c => Assert.Equal(.72, c.After, 10));
        // Every character outside the three quantity statements is preserved.
        var scrub = (string text) => System.Text.RegularExpressions.Regex.Replace(text, @"#2[123]=[^;]*;", "<quantity>");
        Assert.Equal(scrub(Sample), scrub(result.Step));
        Assert.Equal(result.Step, IfcRoofQuantityCorrection.Correct(result.Step).Step);
        Assert.Empty(IfcRoofQuantityCorrection.Correct(result.Step).Changes);
    }

    [Fact]
    public void WritesCorrectedQuantitiesAsStepReals()
    {
        string step = IfcRoofQuantityCorrection.Correct(Sample).Step;
        Assert.Equal("6.", WrittenValue(step, 21));
        Assert.Equal(.72, WrittenReal(step, 22), 10);
        Assert.Equal(.72, WrittenReal(step, 23), 10);
    }

    [Fact]
    public void WritesExponentialQuantitiesWithDecimalPoint()
    {
        // 6 m² x 0.01 mm = 6E-05 m³, which .NET formats without a decimal point.
        var thin = ReplaceRequired(Sample, "#19,150.)", "#19,0.01)");
        thin = ReplaceRequired(thin, "(0.,3.,4.)", "(0.,0.,1.)");
        thin = ReplaceRequired(thin, "0.0668901888", "5.5741824E-06");
        string step = IfcRoofQuantityCorrection.Correct(thin).Step;
        Assert.Equal(6e-5, WrittenReal(step, 22), 15);
        Assert.Equal(6e-5, WrittenReal(step, 23), 15);
    }

    [Fact]
    public void WritesStepRealsRegardlessOfCurrentCulture()
    {
        var original = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.GetCultureInfo("pt-BR");
            string step = IfcRoofQuantityCorrection.Correct(Sample).Step;
            Assert.Equal("6.", WrittenValue(step, 21));
            Assert.Equal(.72, WrittenReal(step, 22), 10);
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = original; }
    }

    private static string ReplaceRequired(string text, string before, string after)
    {
        Assert.Contains(before, text, StringComparison.Ordinal);
        return text.Replace(before, after, StringComparison.Ordinal);
    }

    private static string WrittenValue(string step, int id)
    {
        var match = System.Text.RegularExpressions.Regex.Match(step, $@"#{id}=IFCQUANTITY\w+\('\w+',\$,\$,([^,]*),\$\);");
        Assert.True(match.Success, $"Quantitativo #{id} ausente ou malformado.");
        return match.Groups[1].Value;
    }

    private static double WrittenReal(string step, int id)
    {
        string value = WrittenValue(step, id);
        // ISO 10303-21 REAL: the decimal point is mandatory, also before an exponent.
        Assert.Matches(@"^[+-]?[0-9]+\.[0-9]*(E[+-]?[0-9]+)?$", value);
        return double.Parse(value, System.Globalization.CultureInfo.InvariantCulture);
    }

    [Fact]
    public void SupportsMetersAndAsymmetricProfiles()
    {
        var meter = Sample.Replace(".MILLI.,.METRE.", "$,.METRE.", StringComparison.Ordinal)
            .Replace("3000.", "3.", StringComparison.Ordinal).Replace("2000.", "2.", StringComparison.Ordinal)
            .Replace(",150.)", ",0.15)", StringComparison.Ordinal);
        Assert.Equal(3, IfcRoofQuantityCorrection.Correct(meter).Changes.Count);
        var triangle = Sample.Replace("(3000.,2000.),(0.,2000.)", "(3000.,4000.)", StringComparison.Ordinal);
        Assert.Equal(3, IfcRoofQuantityCorrection.Correct(triangle).Changes.Count);
    }

    [Theory]
    [InlineData("IFCROOF(", "IFCBUILDINGELEMENTPROXY(")]
    [InlineData("'any-id',.ROOF.", "'any-id',.FLOOR.")]
    [InlineData("0.55741824", "5.5")]
    public void LeavesUnrelatedDataUntouched(string before, string after)
    {
        string step = Sample.Replace(before, after, StringComparison.Ordinal);
        var result = IfcRoofQuantityCorrection.Correct(step);
        Assert.Empty(result.Changes);
        Assert.Equal(step, result.Step);
    }

    [Theory]
    [InlineData("#15=IFCEXTRUDEDAREASOLID", "#15=IFCPOLYGONALFACESET")]
    [InlineData("#16=IFCARBITRARYCLOSEDPROFILEDEF", "#16=IFCARBITRARYPROFILEDEFWITHVOIDS")]
    [InlineData("#17=IFCINDEXEDPOLYCURVE(#18,$,.F.)", "#17=IFCINDEXEDPOLYCURVE(#18,(IFCARCINDEX((1,2,3))),.F.)")]
    [InlineData("0.0668901888", "0.5")]
    [InlineData(".MILLI.,.METRE.", ".KILO.,.METRE.")]
    public void RejectsUnsupportedOrUnexplainedDifferences(string before, string after)
        => Assert.Throws<InvalidDataException>(() => IfcRoofQuantityCorrection.Correct(Sample.Replace(before, after, StringComparison.Ordinal)));

    [Theory]
    [InlineData("\n")]
    [InlineData("\r\n")]
    public void RejectsOpeningsAndSharedQuantities(string lineEnding)
    {
        var sample = Sample.ReplaceLineEndings(lineEnding);
        const string marker = "#25=IFCRELDEFINESBYPROPERTIES";
        const string opening = "#26=IFCRELVOIDSELEMENT('v',$,$,$,#12,#99);";
        var withOpening = sample.Replace(marker, opening + lineEnding + marker, StringComparison.Ordinal);
        Assert.Contains(opening, withOpening);
        Assert.Throws<InvalidDataException>(() => IfcRoofQuantityCorrection.Correct(withOpening));
        Assert.Throws<InvalidDataException>(() => IfcRoofQuantityCorrection.Correct(sample.Replace("(#12),#24", "(#12,#99),#24", StringComparison.Ordinal)));
    }

    [Fact]
    public void PilotCorrectionPreservesGeometryAndCanBeRepeated()
    {
        string? file = Environment.GetEnvironmentVariable("ENGINEERING_BIM_ROOF_IFC_FILE");
        if (string.IsNullOrWhiteSpace(file)) { Assert.Skip("Informe ENGINEERING_BIM_ROOF_IFC_FILE para reproduzir o IFC da cobertura."); return; }
        var result = IfcRoofQuantityCorrection.Correct(File.ReadAllText(file));
        Assert.Equal(6, result.Changes.Count);
        Assert.Equal(4.6527823933642125, result.Changes.Where(c => c.Name == "NetVolume").Sum(c => c.After), 8);
        Assert.Empty(IfcRoofQuantityCorrection.Correct(result.Step).Changes);
        string? output = Environment.GetEnvironmentVariable("ENGINEERING_BIM_ROOF_IFC_OUTPUT");
        if (!string.IsNullOrWhiteSpace(output)) File.WriteAllText(output, result.Step);
    }
}
