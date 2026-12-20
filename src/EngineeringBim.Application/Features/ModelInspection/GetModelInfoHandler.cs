namespace EngineeringBim.Application.Features.ModelInspection;

public sealed class GetModelInfoHandler(IModelInfoReader reader)
{
    private readonly IModelInfoReader _reader = reader ?? throw new ArgumentNullException(nameof(reader));

    public ModelInfo? Execute()
    {
        var info = _reader.Read();
        if (info is null) return null;

        return info with
        {
            DocumentTitle = string.IsNullOrWhiteSpace(info.DocumentTitle)
                ? "Sem título" : info.DocumentTitle
        };
    }
}
