namespace EngineeringBim.Application.Features.VisualExports;

public sealed record VisualExportRequest(string ProjectCode, string Revision, string OutputRoot)
{
    public void Validate()
    {
        ValidateToken(ProjectCode, "Projeto");
        ValidateToken(Revision, "Revisão");
        if (string.IsNullOrWhiteSpace(OutputRoot) || !Path.IsPathFullyQualified(OutputRoot))
            throw new InvalidOperationException("Selecione uma pasta de saída absoluta.");
    }

    internal static void ValidateToken(string? value, string label)
    {
        if (string.IsNullOrEmpty(value) || value.Length > 40 || !char.IsAsciiLetterOrDigit(value[0])
            || value.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('-' or '_')))
            throw new InvalidOperationException($"{label} deve conter de 1 a 40 letras sem acento, números, hífens ou sublinhados e começar com letra ou número.");
    }
}

public static class VisualExportNames
{
    public static string FileStem(VisualExportRequest request, string viewId)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();
        if (viewId is not ("V01" or "V02"))
            throw new InvalidOperationException("A exportação aceita apenas V01 e V02.");
        return $"{request.ProjectCode}_{request.Revision}_{viewId}";
    }

    public static string RunFolder(VisualExportRequest request, DateTimeOffset utc, Guid runId)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();
        return $"VIS-004_{request.ProjectCode}_{request.Revision}_{utc.UtcDateTime:yyyyMMddTHHmmssZ}_{runId:N}";
    }
}