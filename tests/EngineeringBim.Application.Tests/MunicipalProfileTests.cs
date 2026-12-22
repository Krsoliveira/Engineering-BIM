using EngineeringBim.Application.Features.MunicipalRules;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class MunicipalProfileTests
{
    private static readonly DateOnly Today = new(2026, 12, 22);
    private static MunicipalRule Rule(string key = "recuo") =>
        new(key, 0, "m", "Lei municipal", "https://example.gov.br/lei", "Art. 1",
            "2020-01-01", null, "2026-12-01");
    private static MunicipalProfile Profile(params MunicipalRule[] rules) =>
        new(1, "Município de teste", "SP", "Zona de teste", "R01", rules);

    [Fact]
    public void CompleteProfileStillRequiresIndependentReview()
    {
        var result = MunicipalProfileValidator.Validate(Profile(Rule()), Today);
        Assert.Empty(result.Errors);
        Assert.Single(result.Warnings);
    }

    [Fact]
    public void MissingDataIsReported()
    {
        var result = MunicipalProfileValidator.Validate(new MunicipalProfile(1, null, null, null, null, []), Today);
        Assert.True(result.Warnings.Count >= 5);
    }

    [Fact]
    public void DuplicateRulesAndReversedDatesAreErrors()
    {
        var result = MunicipalProfileValidator.Validate(Profile(Rule(), Rule("RECUO") with
        { EffectiveFrom = "2025-01-01", EffectiveUntil = "2024-01-01" }), Today);
        Assert.True(result.Errors.Count >= 2);
    }

    [Fact]
    public void ExpiredAndIncompleteRuleProducesWarnings()
    {
        var result = MunicipalProfileValidator.Validate(Profile(Rule() with
        { Value = null, SourceUrl = null, ReviewDate = null, EffectiveUntil = "2024-01-01" }), Today);
        Assert.True(result.Warnings.Count >= 5);
    }

    [Fact]
    public void RejectsUnknownAndDuplicateJsonProperties()
    {
        Assert.ThrowsAny<Exception>(() => MunicipalProfile.Parse("""{"schemaVersion":1,"schemaVersion":1}"""));
        Assert.ThrowsAny<Exception>(() => MunicipalProfile.Parse("""{"schemaVersion":1,"unexpected":true}"""));
    }
}