using System.Security.Cryptography;
using System.Text.Json;
using EngineeringBim.Application.Features.WallTakeoffs;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class WallTakeoffRunTests : IDisposable
{
    private static readonly DateTimeOffset Utc = new(2026, 12, 25, 12, 0, 0, TimeSpan.Zero);
    private const string Rules = """{"schemaVersion":1,"projectCode":"OBRA-1","wallTypes":[{"name":"Parede básica:Bloco 150","category":"alvenaria"}]}""";
    private readonly string _root = Directory.CreateTempSubdirectory("ebim-paredes-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string Save(string name, string content)
    {
        var path = Path.Combine(_root, name);
        File.WriteAllText(path, content);
        return path;
    }

    private WallTakeoffRunResult Run(string step, string rules = Rules) =>
        WallTakeoffRun.Execute(Save("obra.ifc", step), Save("regras.json", rules), _root, Utc, Guid.Empty);

    [Fact]
    public void WritesTheMemoryWithSourcePhaseAndReleaseState()
    {
        var result = Run(WallTakeoffTests.Sample);
        Assert.Equal("PAREDES_OBRA-1_20261225T120000Z_" + Guid.Empty.ToString("N"), Path.GetFileName(result.Directory));
        Assert.Equal(["levantamento.json", "paredes.csv", "resumo.csv", "vaos.csv"],
            Directory.GetFiles(result.Directory).Select(Path.GetFileName).Order(StringComparer.Ordinal));
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(result.Directory, "levantamento.json")));
        var root = json.RootElement;
        Assert.Equal(12, root.GetProperty("masonryNetAreaSquareMeters").GetDouble(), 9);
        Assert.Equal("não liberado para orçamento", root.GetProperty("release").GetString());
        Assert.Equal("não informada no IFC", root.GetProperty("phase").GetString());
        Assert.Equal(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(_root, "obra.ifc")))).ToLowerInvariant(),
            root.GetProperty("source").GetProperty("ifcSha256").GetString());
        Assert.Equal("confirmed", root.GetProperty("walls")[0].GetProperty("check").GetProperty("status").GetString());
        Assert.DoesNotContain("999", File.ReadAllText(Path.Combine(result.Directory, "paredes.csv")), StringComparison.Ordinal);
    }

    [Fact]
    public void CsvOpensInPortugueseExcel()
    {
        var folder = Run(WallTakeoffTests.Sample).Directory;
        Assert.Equal([0xEF, 0xBB, 0xBF], File.ReadAllBytes(Path.Combine(folder, "resumo.csv"))[..3]);
        Assert.Equal("alvenaria;Parede básica:Bloco 150;150,0;1;12,000;3,000;0;não informada no IFC;não liberado para orçamento",
            File.ReadAllLines(Path.Combine(folder, "resumo.csv"))[1]);
        Assert.Equal("100;200;o1;2000,0;1500,0;3,000;", File.ReadAllLines(Path.Combine(folder, "vaos.csv"))[1]);
    }

    [Fact]
    public void WritesThePhaseNamesAndTheirLimits()
    {
        const string phase = "#60=IFCPROPERTYSINGLEVALUE('FaseCriacao',$,IFCLABEL('=Etapa;1'),$);"
            + "#61=IFCPROPERTYSINGLEVALUE('FaseDemolicao',$,IFCLABEL('Etapa 2'),$);#62=IFCPROPERTYSET('f',$,'EBIM_Fase',$,(#60,#61));"
            + "#63=IFCRELDEFINESBYPROPERTIES('r7',$,$,$,(#10),#62);\nENDSEC;";
        var folder = Run(WallTakeoffTests.Sample.Replace("ENDSEC;", phase, StringComparison.Ordinal)).Directory;
        Assert.EndsWith(";\"'=Etapa;1\";não liberado para orçamento", File.ReadAllLines(Path.Combine(folder, "resumo.csv"))[1], StringComparison.Ordinal);
        Assert.EndsWith(";\"'=Etapa;1\";não liberado para orçamento;Etapa 2;", File.ReadAllLines(Path.Combine(folder, "paredes.csv"))[1], StringComparison.Ordinal);
        using var json = JsonDocument.Parse(File.ReadAllText(Path.Combine(folder, "levantamento.json")));
        var root = json.RootElement;
        Assert.Equal("informada no IFC", root.GetProperty("phase").GetString());
        Assert.Equal("=Etapa;1", root.GetProperty("subtotals")[0].GetProperty("createdPhase").GetString());
        Assert.Equal("Etapa 2", root.GetProperty("walls")[0].GetProperty("wall").GetProperty("phase").GetProperty("demolished").GetString());
        var limits = root.GetProperty("limitations").EnumerateArray().Select(item => item.GetString()!).ToArray();
        Assert.Contains(limits, text => text.Contains("fase de demolição", StringComparison.Ordinal));
        Assert.DoesNotContain(limits, text => text.Contains("sem fase confiável", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("'=1+1'", "'=1+1;w1;")]
    [InlineData("'a;\"b'", "\"a;\"\"b\";w1;")]
    public void CsvNeutralizesFormulasAndSeparatorsFromTheIfc(string tag, string expected)
    {
        var folder = Run(WallTakeoffTests.Sample.Replace("'100'", tag, StringComparison.Ordinal)).Directory;
        Assert.StartsWith(expected, File.ReadAllLines(Path.Combine(folder, "paredes.csv"))[1], StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("DATA;", Rules)]
    [InlineData(WallTakeoffTests.Sample, "{}")]
    [InlineData(WallTakeoffTests.Sample, """{"schemaVersion":1,"projectCode":"..\\fora","wallTypes":[{"name":"A","category":"fora"}]}""")]
    public void InvalidInputCreatesNoFolder(string step, string rules)
    {
        Assert.ThrowsAny<Exception>(() => Run(step, rules));
        Assert.Empty(Directory.GetDirectories(_root));
    }

    [Fact]
    public void DoesNotOverwriteAPreviousRun()
    {
        Run(WallTakeoffTests.Sample);
        Assert.Throws<IOException>(() => Run(WallTakeoffTests.Sample));
    }

    [Fact]
    public void RejectsAMissingOrRelativeOutputFolder()
    {
        Assert.Throws<InvalidOperationException>(() => WallTakeoffRun.Execute("a.ifc", "b.json", "saida", Utc, Guid.Empty));
        Assert.Throws<DirectoryNotFoundException>(() => WallTakeoffRun.Execute("a.ifc", "b.json", Path.Combine(_root, "x"), Utc, Guid.Empty));
    }
}
