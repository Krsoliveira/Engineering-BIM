using EngineeringBim.Application.Features.ModelWriting;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class ModelWarningSummaryTests
{
    [Fact]
    public void NoWarningsProducesNoText() => Assert.Equal("", ModelWarningSummary.Format([]));

    [Fact]
    public void BlankWarningsAreIgnored() => Assert.Equal("", ModelWarningSummary.Format(["", "  "]));

    [Fact]
    public void RepeatedWarningsAreListedOnceInOriginalOrder() =>
        Assert.Equal("Avisos do Revit (2):\n• Segundo\n• Primeiro",
            ModelWarningSummary.Format(["Segundo", "Primeiro", " Segundo "]));

    [Fact]
    public void ExactlyTheMaximumIsListedInFull()
    {
        var text = ModelWarningSummary.Format(Warnings(ModelWarningSummary.MaximumListed));
        Assert.Contains($"• Aviso {ModelWarningSummary.MaximumListed}", text, StringComparison.Ordinal);
        Assert.DoesNotContain("Mais", text, StringComparison.Ordinal);
    }

    [Fact]
    public void ExcessWarningsAreCountedInsteadOfListed()
    {
        var text = ModelWarningSummary.Format(Warnings(ModelWarningSummary.MaximumListed + 3));
        Assert.StartsWith($"Avisos do Revit ({ModelWarningSummary.MaximumListed + 3}):", text, StringComparison.Ordinal);
        Assert.DoesNotContain($"• Aviso {ModelWarningSummary.MaximumListed + 1}", text, StringComparison.Ordinal);
        Assert.EndsWith("Mais 3 não listados.", text, StringComparison.Ordinal);
    }

    [Fact]
    public void MissingListIsRejected() =>
        Assert.Throws<ArgumentNullException>(() => ModelWarningSummary.Format(null!));

    private static string[] Warnings(int count) =>
        Enumerable.Range(1, count).Select(number => $"Aviso {number}").ToArray();
}
