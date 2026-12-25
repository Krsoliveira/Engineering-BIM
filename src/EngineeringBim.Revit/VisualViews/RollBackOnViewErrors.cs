using Autodesk.Revit.DB;

namespace EngineeringBim.Revit.VisualViews;

internal sealed class RollBackOnViewErrors : IFailuresPreprocessor
{
    internal List<string> Messages { get; } = [];
    internal List<string> Warnings { get; } = [];

    public FailureProcessingResult PreprocessFailures(FailuresAccessor accessor)
    {
        var hasError = false;
        foreach (var failure in accessor.GetFailureMessages())
        {
            if (failure.GetSeverity() is FailureSeverity.Error or FailureSeverity.DocumentCorruption)
            {
                hasError = true;
                Messages.Add(failure.GetDescriptionText());
            }
            else if (failure.GetSeverity() == FailureSeverity.Warning)
            {
                Warnings.Add(failure.GetDescriptionText());
            }
        }
        return hasError ? FailureProcessingResult.ProceedWithRollBack : FailureProcessingResult.Continue;
    }
}
