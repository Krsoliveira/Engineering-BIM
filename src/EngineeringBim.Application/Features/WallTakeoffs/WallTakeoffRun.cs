using System.Security.Cryptography;
using System.Text;

namespace EngineeringBim.Application.Features.WallTakeoffs;

public sealed record WallTakeoffRunResult(string Directory, WallTakeoff Takeoff);

/// <summary>Measures one IFC file and writes the memory to a new folder. The IFC is only read.</summary>
public static class WallTakeoffRun
{
    public static WallTakeoffRunResult Execute(string ifcPath, string classificationPath, string outputRoot, DateTimeOffset utc, Guid runId)
    {
        if (string.IsNullOrWhiteSpace(outputRoot) || !Path.IsPathFullyQualified(outputRoot))
            throw new InvalidOperationException("Selecione uma pasta de saída absoluta.");
        if (!Directory.Exists(outputRoot)) throw new DirectoryNotFoundException("A pasta de saída selecionada não existe.");

        // The hash and the measures must come from the same bytes.
        var ifc = File.ReadAllBytes(ifcPath);
        var rules = File.ReadAllBytes(classificationPath);
        var classification = WallClassification.Parse(Decode(rules));
        var takeoff = WallTakeoff.Build(IfcWallReader.Read(Decode(ifc)), classification);
        var source = new WallTakeoffSource(classification.ProjectCode!, Path.GetFileName(ifcPath), Hash(ifc), Hash(rules), utc);

        var output = Path.Combine(outputRoot, $"PAREDES_{source.ProjectCode}_{utc.UtcDateTime:yyyyMMddTHHmmssZ}_{runId:N}");
        if (Directory.Exists(output) || File.Exists(output)) throw new IOException("A pasta de execução já existe.");
        Directory.CreateDirectory(output);
        WriteNew(Path.Combine(output, "levantamento.json"), WallTakeoffReport.ToJson(takeoff, source), bom: false);
        // Excel needs the byte order mark to read the accents.
        WriteNew(Path.Combine(output, "resumo.csv"), WallTakeoffReport.SubtotalsToCsv(takeoff), bom: true);
        WriteNew(Path.Combine(output, "paredes.csv"), WallTakeoffReport.WallsToCsv(takeoff), bom: true);
        WriteNew(Path.Combine(output, "vaos.csv"), WallTakeoffReport.OpeningsToCsv(takeoff), bom: true);
        return new(output, takeoff);
    }

    private static string Decode(byte[] content)
    {
        using var reader = new StreamReader(new MemoryStream(content), Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string Hash(byte[] content) => Convert.ToHexString(SHA256.HashData(content)).ToLowerInvariant();

    private static void WriteNew(string path, string content, bool bom)
    {
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        using var writer = new StreamWriter(stream, new UTF8Encoding(bom));
        writer.Write(content);
    }
}
