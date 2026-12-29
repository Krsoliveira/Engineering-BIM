using System.Globalization;
using EngineeringBim.Application.Features.LevelPlanning;

namespace EngineeringBim.Application.Features.ProjectProfiles;

/// <summary>What the model has at each level. Elevations in millimetres, relative to the project origin.</summary>
public sealed record ProfileModelLevel(
    string Name,
    double ProjectElevationMillimeters,
    IReadOnlyList<double> WallTopElevationsMillimeters,
    IReadOnlyList<double> FloorTopElevationsMillimeters);

public enum ProfileComparisonStatus
{
    Match,
    Divergent,
    MissingInModel,
    NotInformed,
    NotCompared
}

public sealed record ProfileComparisonItem(
    string Story,
    string Subject,
    double? ExpectedElevationMillimeters,
    ProfileComparisonStatus Status,
    string Explanation);

/// <summary>Compares the profile with the model. It never proposes or makes changes.</summary>
public static class ProfileModelComparison
{
    public const double ToleranceMillimeters = LevelPlanPreview.ToleranceMillimeters;
    public const int MaximumListedElevations = 4;
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("pt-BR");

    public static IReadOnlyList<ProfileComparisonItem> Create(ProjectProfile profile, IReadOnlyList<ProfileModelLevel> levels)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(levels);
        if (ProjectProfileValidator.Validate(profile).Errors.Count > 0)
            throw new InvalidOperationException("Corrija os erros do perfil antes de comparar com o modelo.");
        return [.. profile.Stories!.SelectMany(story => CompareStory(story, levels))];
    }

    private static IEnumerable<ProfileComparisonItem> CompareStory(ProfileStory story, IReadOnlyList<ProfileModelLevel> levels)
    {
        var level = levels.FirstOrDefault(item => string.Equals(item.Name, story.Name, StringComparison.OrdinalIgnoreCase));
        yield return CompareLevel(story, level, levels);
        foreach (var element in ProfileHeights.Elements)
        {
            var height = story.Heights?.FirstOrDefault(item => item.Element == element);
            if (height?.Status != ProfileHeights.NotApplicable) yield return CompareHeight(story, element, height, level);
        }
    }

    private static ProfileComparisonItem CompareLevel(ProfileStory story, ProfileModelLevel? level, IReadOnlyList<ProfileModelLevel> levels)
    {
        double expected = story.ProjectElevation!.Value;
        ProfileComparisonItem Item(ProfileComparisonStatus status, string explanation) => new(story.Name!, "Nível", expected, status, explanation);

        if (level is not null)
            return IsSame(level.ProjectElevationMillimeters, expected)
                ? Item(ProfileComparisonStatus.Match, "Mesmo nome e mesma cota.")
                : Item(ProfileComparisonStatus.Divergent, $"No modelo, a cota é {Number(level.ProjectElevationMillimeters)} mm.");
        var sameElevation = levels.FirstOrDefault(item => IsSame(item.ProjectElevationMillimeters, expected));
        return Item(ProfileComparisonStatus.MissingInModel, sameElevation is null
            ? "Não há nível com esse nome nem com essa cota."
            : $"Não há nível com esse nome. O nível {sameElevation.Name} tem essa cota.");
    }

    private static ProfileComparisonItem CompareHeight(ProfileStory story, string element, ProfileHeight? height, ProfileModelLevel? level)
    {
        var expected = height is null ? null : ProfileHeights.ResolveElevation(story, height);
        ProfileComparisonItem Item(ProfileComparisonStatus status, string explanation) =>
            new(story.Name!, ProfileHeights.Describe(element), expected, status, explanation);

        if (expected is not double elevation)
            return Item(ProfileComparisonStatus.NotInformed, "O perfil não informa uma cota para comparar.");
        if (element is not (ProfileHeights.FinishedFloor or ProfileHeights.WallTop))
            return Item(ProfileComparisonStatus.NotCompared, "Esta versão não lê este elemento no modelo. Confira no Revit.");
        if (level is null)
            return Item(ProfileComparisonStatus.MissingInModel, "O nível não foi encontrado pelo nome.");

        var isWall = element == ProfileHeights.WallTop;
        var found = isWall ? level.WallTopElevationsMillimeters : level.FloorTopElevationsMillimeters;
        var subject = isWall ? "parede(s)" : "piso(s)";
        if (found.Count == 0) return Item(ProfileComparisonStatus.MissingInModel, $"Não há {subject} neste nível.");
        var different = found.Where(value => !IsSame(value, elevation)).ToArray();
        if (different.Length == 0) return Item(ProfileComparisonStatus.Match, $"{found.Count} {subject} com essa cota.");
        // Laje e contrapiso ficam abaixo do piso acabado. Basta que o topo mais alto confira.
        if (!isWall && IsSame(found.Max(), elevation))
            return Item(ProfileComparisonStatus.Match, $"O piso mais alto tem essa cota. Outros {different.Length} estão abaixo.");
        return Item(ProfileComparisonStatus.Divergent, $"{different.Length} de {found.Count} {subject} em outra cota: {List(different)}.");
    }

    private static bool IsSame(double first, double second) => Math.Abs(first - second) <= ToleranceMillimeters;

    private static string List(IEnumerable<double> values)
    {
        var distinct = values.Select(Number).Distinct().ToArray();
        var listed = string.Join("; ", distinct.Take(MaximumListedElevations)) + " mm";
        return distinct.Length > MaximumListedElevations ? $"{listed} e mais {distinct.Length - MaximumListedElevations}" : listed;
    }

    internal static string Number(double value) => value.ToString("#,##0.###", Culture);
}
