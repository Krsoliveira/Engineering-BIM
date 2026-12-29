namespace EngineeringBim.Application.Features.ProjectProfiles;

internal static class ProfileHeightValidator
{
    internal static void Validate(ProfileStory?[] stories, List<string> errors, List<string> warnings)
    {
        // Arquivos anteriores ao ADR-034 não têm alturas e continuam válidos.
        if (stories.All(story => story?.Heights is null)) return;
        foreach (var story in stories.OfType<ProfileStory>()) ValidateStory(story, errors, warnings);
    }

    private static void ValidateStory(ProfileStory story, List<string> errors, List<string> warnings)
    {
        var name = story.Name ?? "pavimento";
        var heights = (story.Heights ?? []).OfType<ProfileHeight>().ToArray();
        if (heights.Length != (story.Heights?.Length ?? 0)) errors.Add($"{name}: altura vazia.");
        if (heights.GroupBy(height => height.Element).Any(group => group.Count() > 1))
            errors.Add($"{name}: elemento repetido nas alturas.");

        foreach (var height in heights) ValidateHeight(story, height, $"{name}, {ProfileHeights.Describe(height.Element)}", errors, warnings);
        foreach (var element in ProfileHeights.Elements.Where(element => heights.All(height => height.Element != element)))
            warnings.Add($"{name}, {ProfileHeights.Describe(element)}: altura não informada.");
        CheckOrder(story, heights, name, errors, warnings);
    }

    private static void ValidateHeight(ProfileStory story, ProfileHeight height, string label, List<string> errors, List<string> warnings)
    {
        if (!ProfileHeights.Elements.Contains(height.Element))
        {
            errors.Add($"{label}: elemento inválido ({height.Element ?? "vazio"}).");
            return;
        }
        if (height.Status == ProfileHeights.NotApplicable)
        {
            if (height.ValueMillimeters is not null || height.Measure is not null)
                errors.Add($"{label}: não se aplica, então não pode ter valor nem forma de medir.");
            return;
        }
        if (height.Status is not ("USER_DEFINED" or "PROVISIONAL" or "CONFIRMED")) errors.Add($"{label}: estado inválido.");
        else if (height.Status == "PROVISIONAL") warnings.Add($"{label}: altura provisória.");

        var isMeasureValid = height.Measure is ProfileHeights.ProjectElevation or ProfileHeights.AboveLevel
            || height.Measure == ProfileHeights.AboveFinishedFloor && height.Element != ProfileHeights.FinishedFloor;
        if (!isMeasureValid) errors.Add($"{label}: informe se o valor é cota do projeto ou altura relativa.");
        if (height.ValueMillimeters is not double value) warnings.Add($"{label}: valor não informado.");
        else if (!double.IsFinite(value)) errors.Add($"{label}: valor inválido.");
        else if (isMeasureValid && ProfileHeights.ResolveElevation(story, height) is null)
            warnings.Add($"{label}: cota não calculada. Informe a referência usada, o piso acabado ou o nível.");

        if (string.IsNullOrWhiteSpace(height.Source)) warnings.Add($"{label}: origem da medida não informada.");
        if (string.IsNullOrWhiteSpace(height.Revision)) warnings.Add($"{label}: revisão da medida não informada.");
        // Beiral e cobertura têm face superior e inferior, com cotas diferentes.
        if (height.Element is ProfileHeights.Eaves or ProfileHeights.Roof && string.IsNullOrWhiteSpace(height.Point))
            warnings.Add($"{label}: ponto medido não informado.");
    }

    private static void CheckOrder(ProfileStory story, ProfileHeight[] heights, string name, List<string> errors, List<string> warnings)
    {
        double? Find(string element) => heights.FirstOrDefault(height => height.Element == element) is { } height
            ? ProfileHeights.ResolveElevation(story, height) : null;

        if (Find(ProfileHeights.FinishedFloor) is double floor)
            foreach (var element in ProfileHeights.Elements.Where(element => element != ProfileHeights.FinishedFloor))
                if (Find(element) <= floor)
                    errors.Add($"{name}, {ProfileHeights.Describe(element)}: a cota não está acima do piso acabado.");
        if (Find(ProfileHeights.Eaves) > Find(ProfileHeights.Roof))
            warnings.Add($"{name}: o beiral está acima da cobertura. Confira os pontos medidos.");
    }
}
