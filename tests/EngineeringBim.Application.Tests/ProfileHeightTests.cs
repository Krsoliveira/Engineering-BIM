using EngineeringBim.Application.Features.ProjectProfiles;
using Xunit;

namespace EngineeringBim.Application.Tests;

// Todas as medidas são fictícias.
public sealed class ProfileHeightTests
{
    private static ProfileHeight Height(string element, double? value, string? measure = ProfileHeights.AboveFinishedFloor, string? status = "CONFIRMED") =>
        new(element, measure, value, "Face superior", "Exemplo", "R01", status);

    private static ProfileHeight Skip(string element) => new(element, null, null, null, null, null, ProfileHeights.NotApplicable);

    private static ProfileHeight[] GroundHeights() =>
        [Height(ProfileHeights.FinishedFloor, 50, ProfileHeights.AboveLevel), Height(ProfileHeights.WallTop, 2500),
            Height(ProfileHeights.BeamTop, 2900, ProfileHeights.ProjectElevation), Skip(ProfileHeights.Eaves), Skip(ProfileHeights.Roof)];

    private static ProfileHeight[] UpperHeights() =>
        [Height(ProfileHeights.FinishedFloor, 3150, ProfileHeights.ProjectElevation), Height(ProfileHeights.WallTop, 2500),
            Height(ProfileHeights.BeamTop, 2700), Height(ProfileHeights.Eaves, 2800), Height(ProfileHeights.Roof, 4000)];

    private static ProjectProfile Profile(ProfileHeight[]? ground, ProfileHeight[]? upper, string intervention = "NEW_CONSTRUCTION") =>
        new(1, "CONFIRMED", "EXEMPLO", "R01", intervention, "mm", new("Origem", 0, "CONFIRMED"),
            [new("Térreo", 0, "CONFIRMED", ground), new("Superior", 3100, "CONFIRMED", upper)], null, null);

    private static ProjectProfile Ground(params ProfileHeight[] heights) =>
        Profile(heights, UpperHeights()) with { Status = "DRAFT" };

    [Theory]
    [InlineData("NEW_CONSTRUCTION")]
    [InlineData("EXTENSION")]
    public void TwoStoriesWithTheirOwnHeightsCanBeConfirmed(string intervention)
    {
        var result = ProjectProfileValidator.Validate(Profile(GroundHeights(), UpperHeights(), intervention));
        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void RelativeHeightsAreConvertedToProjectElevations()
    {
        var stories = Profile(GroundHeights(), UpperHeights()).Stories!;
        Assert.Equal([50, 2550, 2900, null, null], stories[0].Heights!.Select(height => ProfileHeights.ResolveElevation(stories[0], height)));
        Assert.Equal([3150, 5650, 5850, 5950, 7150], stories[1].Heights!.Select(height => ProfileHeights.ResolveElevation(stories[1], height)));
    }

    [Fact]
    public void ProfilesWithoutHeightsRemainValid()
    {
        var result = ProjectProfileValidator.Validate(Profile(null, null));
        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void MissingHeightsAreReportedInEachStory()
    {
        var result = ProjectProfileValidator.Validate(Profile(GroundHeights()[..2], null) with { Status = "DRAFT" });
        Assert.Empty(result.Errors);
        Assert.Equal(3, result.Warnings.Count(warning => warning.StartsWith("Térreo,") && warning.Contains("não informada")));
        Assert.Equal(5, result.Warnings.Count(warning => warning.StartsWith("Superior,") && warning.Contains("não informada")));
    }

    [Fact]
    public void AMissingFinishedFloorIsNotAssumedToBeTheLevel()
    {
        var profile = Ground(Height(ProfileHeights.WallTop, 2500));
        Assert.Null(ProfileHeights.ResolveElevation(profile.Stories![0], profile.Stories[0].Heights![0]));
        Assert.Contains(ProjectProfileValidator.Validate(profile).Warnings, warning => warning.Contains("cota não calculada"));
    }

    [Fact]
    public void MissingOriginRevisionAndPointAreReported()
    {
        var warnings = ProjectProfileValidator.Validate(Ground(
            new ProfileHeight(ProfileHeights.Roof, ProfileHeights.ProjectElevation, 4000, null, " ", null, "PROVISIONAL"))).Warnings;
        foreach (var text in new[] { "origem da medida", "revisão da medida", "ponto medido", "provisória" })
            Assert.Contains(warnings, warning => warning.StartsWith("Térreo, Cobertura") && warning.Contains(text));
    }

    [Theory]
    [InlineData("DOOR", ProfileHeights.AboveLevel, 2500d, "CONFIRMED", "elemento inválido")]
    [InlineData(ProfileHeights.WallTop, "CEILING", 2500d, "CONFIRMED", "cota do projeto ou altura relativa")]
    [InlineData(ProfileHeights.WallTop, null, 2500d, "CONFIRMED", "cota do projeto ou altura relativa")]
    [InlineData(ProfileHeights.FinishedFloor, ProfileHeights.AboveFinishedFloor, 0d, "CONFIRMED", "cota do projeto ou altura relativa")]
    [InlineData(ProfileHeights.WallTop, ProfileHeights.AboveLevel, double.NaN, "CONFIRMED", "valor inválido")]
    [InlineData(ProfileHeights.WallTop, ProfileHeights.AboveLevel, 2500d, "OK", "estado inválido")]
    [InlineData(ProfileHeights.Roof, null, 2500d, ProfileHeights.NotApplicable, "não se aplica")]
    public void InvalidHeightsAreErrors(string element, string? measure, double value, string status, string expected) =>
        Assert.Contains(ProjectProfileValidator.Validate(Ground(Height(element, value, measure, status))).Errors, error => error.Contains(expected));

    [Fact]
    public void RepeatedAndEmptyHeightsAreErrors()
    {
        var errors = ProjectProfileValidator.Validate(Ground(Height(ProfileHeights.WallTop, 2500), Height(ProfileHeights.WallTop, 2600), null!)).Errors;
        Assert.Contains(errors, error => error.Contains("repetido"));
        Assert.Contains(errors, error => error.Contains("altura vazia"));
    }

    [Fact]
    public void InconsistentElevationsAreReported()
    {
        var result = ProjectProfileValidator.Validate(Ground(Height(ProfileHeights.FinishedFloor, 100, ProfileHeights.AboveLevel),
            Height(ProfileHeights.WallTop, 100, ProfileHeights.ProjectElevation),
            Height(ProfileHeights.Eaves, 3000), Height(ProfileHeights.Roof, 2900)));
        Assert.Contains(result.Errors, error => error.Contains("não está acima do piso acabado"));
        Assert.Contains(result.Warnings, warning => warning.Contains("beiral está acima da cobertura"));
    }

    [Fact]
    public void AConfirmedProfileRefusesHeightsThatAreNotConfirmed()
    {
        var upper = UpperHeights();
        upper[1] = upper[1] with { Status = "USER_DEFINED" };
        Assert.Contains(ProjectProfileValidator.Validate(Profile(GroundHeights(), upper)).Errors, error => error.Contains("alturas confirmadas"));
    }

    [Fact]
    public void HeightsAreReadFromJsonAndUnknownFieldsAreRefused()
    {
        const string json = """{"schemaVersion":1,"stories":[{"name":"A","projectElevation":0,"heights":[{"element":"WALL_TOP","measure":"ABOVE_LEVEL","valueMillimeters":2500#}]}]}""";
        Assert.Equal(2500, ProjectProfile.Parse(json.Replace("#", "")).Stories![0].Heights![0].ValueMillimeters);
        Assert.ThrowsAny<Exception>(() => ProjectProfile.Parse(json.Replace("#", ",\"valueMeters\":2.5")));
    }

    private static ProfileComparisonItem[] Compare(ProjectProfile profile, params ProfileModelLevel[] levels) =>
        [.. ProfileModelComparison.Create(profile, levels)];

    private static ProfileComparisonItem Find(ProfileComparisonItem[] items, string story, string subject) =>
        Assert.Single(items, item => item.Story == story && item.Subject == subject);

    [Fact]
    public void AModelEqualToTheProfileMatches()
    {
        var items = Compare(Profile(GroundHeights(), UpperHeights()),
            new("Térreo", 0, [2550, 2551], [0, 50]), new("superior", 3100.5, [5650], [3150]));
        Assert.Equal(6, items.Count(item => item.Status == ProfileComparisonStatus.Match));
        Assert.Equal(4, items.Count(item => item.Status == ProfileComparisonStatus.NotCompared));
        Assert.Equal(10, items.Length);
    }

    [Fact]
    public void DifferencesShowWhatTheModelHas()
    {
        var items = Compare(Profile(GroundHeights(), UpperHeights()),
            new("Térreo", 10, [2550, 2700, 2700], [0]), new("Superior", 3100, [], []));
        Assert.Equal((ProfileComparisonStatus.Divergent, "No modelo, a cota é 10 mm."), (Find(items, "Térreo", "Nível").Status, Find(items, "Térreo", "Nível").Explanation));
        Assert.Contains("2 de 3 parede(s) em outra cota: 2.700 mm", Find(items, "Térreo", "Topo das paredes").Explanation);
        Assert.Equal(ProfileComparisonStatus.Divergent, Find(items, "Térreo", "Piso acabado").Status);
        Assert.Equal(ProfileComparisonStatus.MissingInModel, Find(items, "Superior", "Topo das paredes").Status);
    }

    [Theory]
    [InlineData(1, ProfileComparisonStatus.Match)]
    [InlineData(1.01, ProfileComparisonStatus.Divergent)]
    public void TheToleranceIsOneMillimeter(double difference, ProfileComparisonStatus expected) =>
        Assert.Equal(expected, Find(Compare(Profile(GroundHeights(), null) with { Status = "DRAFT" }, new ProfileModelLevel("Térreo", difference, [], [])), "Térreo", "Nível").Status);

    [Fact]
    public void AFloorAboveTheFinishedFloorDiverges() =>
        Assert.Equal(ProfileComparisonStatus.Divergent, Find(Compare(Profile(GroundHeights(), UpperHeights()),
            new ProfileModelLevel("Térreo", 0, [], [50, 80])), "Térreo", "Piso acabado").Status);

    [Fact]
    public void AStoryMissingInTheModelIsNotMatchedOnlyByElevation()
    {
        var items = Compare(Profile(GroundHeights(), UpperHeights()), new ProfileModelLevel("Level 1", 0, [2550], [50]));
        Assert.Equal(ProfileComparisonStatus.MissingInModel, Find(items, "Térreo", "Nível").Status);
        Assert.Contains("O nível Level 1 tem essa cota", Find(items, "Térreo", "Nível").Explanation);
        Assert.Equal(ProfileComparisonStatus.MissingInModel, Find(items, "Térreo", "Topo das paredes").Status);
    }

    [Fact]
    public void AProfileWithoutHeightsShowsTheAbsencesInTheComparison()
    {
        var items = Compare(Profile(null, null), new ProfileModelLevel("Térreo", 0, [2550], [50]));
        Assert.Equal(10, items.Count(item => item.Status == ProfileComparisonStatus.NotInformed));
    }

    [Fact]
    public void AProfileWithErrorsIsNotCompared()
    {
        var profile = Profile(null, null) with { Unit = "m" };
        Assert.Throws<InvalidOperationException>(() => ProfileModelComparison.Create(profile, []));
        Assert.Contains("Modelo não comparado", ProfileSummary.FormatHeadline(ProjectProfileValidator.Validate(profile), null));
    }

    [Fact]
    public void TheSummaryShowsTheInformedValueTheElevationAndTheComparison()
    {
        var profile = Profile(GroundHeights(), UpperHeights());
        var validation = ProjectProfileValidator.Validate(profile);
        var comparison = ProfileModelComparison.Create(profile, [new("Térreo", 0, [2550], [50])]);
        var details = ProfileSummary.FormatDetails(profile, validation, comparison);
        Assert.Contains("Topo das paredes: 2.500 mm acima do piso acabado → cota 2.550 mm (CONFIRMED)", details);
        Assert.Contains("Beiral: não se aplica", details);
        Assert.Contains("Confere · Térreo, Topo das paredes (2.550 mm): 1 parede(s) com essa cota.", details);
        Assert.Contains("3 confere(m)", ProfileSummary.FormatHeadline(validation, comparison));
    }
}
