using System.Buffers.Binary;
using System.Text;
using EngineeringBim.Application.Features.VisualExports;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class VisualExportTests
{
    private const string ValidJson = """
        {"schemaVersion":1,"imageWidthPixels":1920,"formats":["PNG","IFC4RV"]}
        """;

    private static VisualExportRequest Request() => new("RES-001", "R01", Path.GetFullPath("."));

    [Fact]
    public void ConfigurationEnablesBothFormats()
    {
        var config = VisualExportConfiguration.Parse(ValidJson);
        Assert.Equal(1920, config.ImageWidthPixels);
        Assert.True(config.IncludesPng);
        Assert.True(config.IncludesIfc);
    }

    [Fact]
    public void ConfigurationCanSelectOneFormat()
    {
        var config = VisualExportConfiguration.Parse("""{"schemaVersion":1,"imageWidthPixels":512,"formats":["IFC4RV"]}""");
        Assert.False(config.IncludesPng);
        Assert.True(config.IncludesIfc);
    }

    [Theory]
    [InlineData("""{"schemaVersion":2,"imageWidthPixels":1920,"formats":["PNG"]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":255,"formats":["PNG"]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":8193,"formats":["PNG"]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":1920,"formats":[]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":1920,"formats":["PNG","PNG"]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":1920,"formats":["DWG"]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":1920,"formats":["png"]}""")]
    [InlineData("""{"schemaVersion":1,"imageWidthPixels":1920,"formats":null}""")]
    [InlineData("""{"schemaVersion":1,"schemaVersion":1,"imageWidthPixels":1920,"formats":["PNG"]}""")]
    public void InvalidConfigurationsAreRejected(string json)
    {
        Assert.Throws<InvalidOperationException>(() => VisualExportConfiguration.Parse(json));
    }

    [Fact]
    public void UnknownConfigurationPropertiesAreRejected()
    {
        Assert.Throws<System.Text.Json.JsonException>(() =>
            VisualExportConfiguration.Parse("""{"schemaVersion":1,"imageWidthPixels":1920,"formats":["PNG"],"extra":true}"""));
    }

    [Fact]
    public void ShippedConfigurationIsValid()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (!File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) continue;
            var path = Path.Combine(directory.FullName, "src", "EngineeringBim.Revit.Host", "Configuration", "visualization-exports.json");
            var config = VisualExportConfiguration.Parse(File.ReadAllText(path));
            Assert.True(config.IncludesPng);
            Assert.True(config.IncludesIfc);
            return;
        }
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }

    [Theory]
    [InlineData("")]
    [InlineData("../R01")]
    [InlineData("R/01")]
    [InlineData("R\\01")]
    [InlineData("R:01")]
    [InlineData(" R01")]
    [InlineData("R01.")]
    [InlineData("Rêvisão")]
    public void UnsafeRevisionIsRejected(string revision)
    {
        Assert.Throws<InvalidOperationException>(() => (Request() with { Revision = revision }).Validate());
    }

    [Fact]
    public void RelativeOutputIsRejected()
    {
        Assert.Throws<InvalidOperationException>(() => (Request() with { OutputRoot = "relative" }).Validate());
    }

    [Fact]
    public void NamesAreStableAndRestrictedToManagedViews()
    {
        Assert.Equal("RES-001_R01_V01", VisualExportNames.FileStem(Request(), "V01"));
        Assert.Equal("RES-001_R01_V02", VisualExportNames.FileStem(Request(), "V02"));
        Assert.Throws<InvalidOperationException>(() => VisualExportNames.FileStem(Request(), "../V03"));
        var folder = VisualExportNames.RunFolder(Request(), DateTimeOffset.UnixEpoch, Guid.Empty);
        Assert.Equal("VIS-004_RES-001_R01_19700101T000000Z_00000000000000000000000000000000", folder);
    }

    [Fact]
    public void ManifestRecordsRequestedResolutionAndViewOrientation()
    {
        var vector = new ExportVector(1, 2, 3);
        var view = new VisualExportView("V01", "Axonométrica", "uid", 50, "ShadingWithEdges", false, vector, vector, vector);
        var manifest = new VisualExportManifest(1, "RES-001", "R01", DateTimeOffset.UnixEpoch,
            "2026", "build", "meters", "origem interna", 1920, [view], [], []);
        var json = System.Text.Json.JsonSerializer.Serialize(manifest, new System.Text.Json.JsonSerializerOptions
        {
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });
        using var document = System.Text.Json.JsonDocument.Parse(json);
        Assert.Equal(1920, document.RootElement.GetProperty("requestedImageWidthPixels").GetInt32());
        Assert.Equal(3, document.RootElement.GetProperty("views")[0].GetProperty("forwardDirection").GetProperty("z").GetInt32());
    }
    [Theory]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(null, false)]
    public void VisibleLevelsAreReported(bool? levelsHidden, bool reported)
    {
        var vector = new ExportVector(1, 2, 3);
        var view = new VisualExportView("V02", "Superior", "uid", 50, "ShadingWithEdges", true, vector, vector, vector,
            LevelsHidden: levelsHidden);

        var notice = view.DescribeVisibleLevels();

        Assert.Equal(reported, notice is not null);
        if (reported) Assert.Contains("V02", notice);
    }

    [Fact]
    public void PngHeaderReturnsActualDimensions()
    {
        var header = new byte[24];
        new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }.CopyTo(header, 0);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(8, 4), 13);
        Encoding.ASCII.GetBytes("IHDR").CopyTo(header, 12);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(16, 4), 1920);
        BinaryPrimitives.WriteUInt32BigEndian(header.AsSpan(20, 4), 1080);
        using var stream = new MemoryStream(header);
        Assert.Equal(new PngDimensions(1920, 1080), ExportFileHeaders.ReadPngDimensions(stream));
        header[0] = 0;
        using var invalid = new MemoryStream(header);
        Assert.Throws<InvalidDataException>(() => ExportFileHeaders.ReadPngDimensions(invalid));
    }

    [Fact]
    public void TruncatedPngIsRejected()
    {
        using var stream = new MemoryStream([137, 80, 78]);
        Assert.Throws<EndOfStreamException>(() => ExportFileHeaders.ReadPngDimensions(stream));
    }

    [Theory]
    [InlineData("ISO-10303-21;\nHEADER;\nFILE_SCHEMA(('IFC4'));\nENDSEC;", true)]
    [InlineData("ISO-10303-21;\nHEADER;\nFILE_SCHEMA(('IFC2X3'));", false)]
    [InlineData("ISO-10303-21;\nHEADER;\nFILE_SCHEMA(('IFC2X3'));\nENDSEC;\nDATA;\n'IFC4'", false)]
    [InlineData("not an IFC file", false)]
    public void IfcHeaderChecksSchema(string content, bool expected)
    {
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        Assert.Equal(expected, ExportFileHeaders.HasIfc4Header(stream));
    }
}