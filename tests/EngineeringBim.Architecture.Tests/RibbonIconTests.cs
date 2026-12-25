using System.Buffers.Binary;
using System.Text.RegularExpressions;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

// Sem ícone, o botão aparece vazio no Revit; com o nome errado, o plugin não abre.
public sealed class RibbonIconTests
{
    private const int PixelsPerMeterAt192Dpi = 7559;
    private const int PixelsPerPoint = 2;
    private static readonly string Host = Path.Combine(Root(), "src", "EngineeringBim.Revit.Host");
    private static readonly string Builder = File.ReadAllText(Path.Combine(Host, "Ribbon", "RibbonBuilder.cs"));

    [Fact]
    public void EveryButtonHasExactlyItsIconsForBothThemesAndSizes()
    {
        var buttons = Regex.Matches(Builder, @"AddButton<\w+>\(\w+, ""(\w+)""").Select(match => match.Groups[1].Value).ToArray();
        Assert.Equal(11, buttons.Length);
        var expected = from button in buttons from theme in new[] { "light", "dark" } from size in new[] { 32, 16 } select $"{button}-{theme}-{size}.png";
        var actual = Icons().Select(Path.GetFileName);
        Assert.Equal(expected.Order(StringComparer.Ordinal), actual.Order(StringComparer.Ordinal));
    }

    [Fact]
    public void IconsHaveTheSizeAndResolutionTheRibbonExpects()
    {
        foreach (var path in Icons())
        {
            byte[] png = File.ReadAllBytes(path);
            int size = int.Parse(Path.GetFileNameWithoutExtension(path).Split('-')[^1]) * PixelsPerPoint;
            Assert.Equal((size, size), (ReadInt(png, 16), ReadInt(png, 20)));
            int density = png.AsSpan().IndexOf("pHYs"u8);
            Assert.True(density > 0, path);
            Assert.InRange(ReadInt(png, density + 4), PixelsPerMeterAt192Dpi - 1, PixelsPerMeterAt192Dpi + 1);
        }
    }

    [Fact]
    public void IconsAreEmbeddedWithTheNameTheCodeLoads()
    {
        Assert.Contains("Include=\"Ribbon/Icons/*.png\" LogicalName=\"RibbonIcons.%(Filename)%(Extension)\"",
            File.ReadAllText(Path.Combine(Host, "EngineeringBim.Revit.Host.csproj")), StringComparison.Ordinal);
        Assert.Contains("$\"RibbonIcons.{button}-{(dark ? \"dark\" : \"light\")}-{size}.png\"",
            File.ReadAllText(Path.Combine(Host, "Ribbon", "RibbonIcons.cs")), StringComparison.Ordinal);
    }

    [Fact]
    public void IconsFollowTheRevitTheme()
    {
        Assert.Contains("UIThemeManager.CurrentTheme == UITheme.Dark", Builder, StringComparison.Ordinal);
        Assert.Contains("app.ThemeChanged +=", Builder, StringComparison.Ordinal);
    }

    private static string[] Icons() => Directory.GetFiles(Path.Combine(Host, "Ribbon", "Icons"));

    private static int ReadInt(byte[] png, int offset) => BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(offset));

    private static string Root()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
            if (File.Exists(Path.Combine(directory.FullName, "EngineeringBim.slnx"))) return directory.FullName;
        throw new DirectoryNotFoundException("EngineeringBim.slnx");
    }
}
