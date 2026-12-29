using System.Globalization;

namespace EngineeringBim.Application.Features.VisualViews;

public sealed record ExistingVisualView(string UniqueId, string Name, string? ManagedId, string? BlockReason);

public sealed record VisualViewPlanItem(VisualViewDefinition Definition, string? ExistingUniqueId);

public static class VisualViewPlanner
{
    public static IReadOnlyList<VisualViewPlanItem> Plan(
        VisualViewConfiguration configuration, IReadOnlyCollection<ExistingVisualView> existingViews)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        ArgumentNullException.ThrowIfNull(existingViews);
        configuration.Validate();

        if (existingViews.Any(view => string.IsNullOrWhiteSpace(view.UniqueId))
            || existingViews.Select(view => view.UniqueId).Distinct(StringComparer.Ordinal).Count() != existingViews.Count)
            throw new InvalidOperationException("A lista de vistas contém identificadores inválidos ou duplicados.");

        var preferredNames = configuration.Views.Select(view => view.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var claimedNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var plan = new List<VisualViewPlanItem>();
        foreach (var definition in configuration.Views.OrderBy(view => view.Id, StringComparer.Ordinal))
        {
            var managed = existingViews.Where(view => view.ManagedId == definition.Id).ToArray();
            if (managed.Length > 1)
                throw new InvalidOperationException($"Há mais de uma vista gerenciada com o identificador {definition.Id}.");

            var current = managed.SingleOrDefault();
            if (current?.BlockReason is not null)
                throw new InvalidOperationException($"A vista {definition.Id} não pode ser atualizada. {current.BlockReason}");

            bool IsAvailable(string name) => !claimedNames.Contains(name)
                && !existingViews.Any(view => view.UniqueId != current?.UniqueId
                    && string.Equals(view.Name, name, StringComparison.OrdinalIgnoreCase));

            string name;
            // Mantém o nome alternativo já atribuído para que execuções repetidas sejam estáveis.
            if (current is not null && IsAlternativeName(definition.Name, current.Name)
                && !preferredNames.Contains(current.Name) && IsAvailable(current.Name))
            {
                name = current.Name;
            }
            else if (IsAvailable(definition.Name))
            {
                name = definition.Name;
            }
            else
            {
                var suffix = 1;
                do
                {
                    name = AlternativeName(definition.Name, suffix);
                    suffix = checked(suffix + 1);
                }
                while (preferredNames.Contains(name) || !IsAvailable(name));
            }

            claimedNames.Add(name);
            plan.Add(new VisualViewPlanItem(definition with { Name = name }, current?.UniqueId));
        }
        return plan;
    }

    internal static string AlternativeName(string preferred, int number) => number == 1
        ? $"{preferred} (Engineering BIM)"
        : $"{preferred} (Engineering BIM {number.ToString(CultureInfo.InvariantCulture)})";

    private static bool IsAlternativeName(string preferred, string name)
    {
        if (string.Equals(name, AlternativeName(preferred, 1), StringComparison.OrdinalIgnoreCase)) return true;
        var prefix = preferred + " (Engineering BIM ";
        if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) || !name.EndsWith(')')) return false;
        var numberText = name.Substring(prefix.Length, name.Length - prefix.Length - 1);
        return int.TryParse(numberText, NumberStyles.None, CultureInfo.InvariantCulture, out var number)
            && number >= 2 && string.Equals(name, AlternativeName(preferred, number), StringComparison.OrdinalIgnoreCase);
    }
}
