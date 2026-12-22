using EngineeringBim.Application.Features.ProjectProfiles;
using Xunit;

namespace EngineeringBim.Application.Tests;

public sealed class ProjectProfileTests
{
    private static ProjectProfile Profile() => new(1, "DRAFT", null, null, "NEW_CONSTRUCTION", "mm",
        new("Piso acabado", 0, "USER_DEFINED"),
        [new("Térreo", 0, "USER_DEFINED"), new("Superior", 3000, "PROVISIONAL")], null, []);

    [Fact]
    public void DraftReportsProvisionalAndMissingIdentification()
    {
        var result = ProjectProfileValidator.Validate(Profile());
        Assert.Empty(result.Errors);
        Assert.Equal(3, result.Warnings.Count);
        Assert.Contains(result.Warnings, warning => warning.Contains("provisória"));
    }

    [Fact]
    public void ConfirmedRequiresConfirmedValues()
    {
        var result = ProjectProfileValidator.Validate(Profile() with { Status = "CONFIRMED" });
        Assert.Contains(result.Errors, error => error.Contains("confirmado"));
    }

    [Fact]
    public void CompleteExtensionCanBeConfirmed()
    {
        var p = Profile() with
        {
            Status = "CONFIRMED", ProjectCode = "P01", Revision = "R01", Intervention = "EXTENSION",
            VerticalReference = new("Piso existente", 0, "CONFIRMED"),
            Stories = [new("Existente", 0, "CONFIRMED"), new("Superior", 3000, "CONFIRMED")]
        };
        var result = ProjectProfileValidator.Validate(p);
        Assert.Empty(result.Errors);
        Assert.Empty(result.Warnings);
    }

    [Fact]
    public void RejectsInvalidVersionUnitsAndDuplicateElevations()
    {
        var p = Profile() with { SchemaVersion = 2, Unit = "m", Stories = [new("A", 0, "CONFIRMED"), new("B", 0.5, "CONFIRMED")] };
        var result = ProjectProfileValidator.Validate(p);
        Assert.True(result.Errors.Count >= 3);
    }

    [Fact]
    public void RejectsUnknownAndDuplicateJsonFields()
    {
        Assert.ThrowsAny<Exception>(() => ProjectProfile.Parse("""{"schemaVersion":1,"schemaVersion":1}"""));
        Assert.ThrowsAny<Exception>(() => ProjectProfile.Parse("""{"schemaVersion":1,"extra":true}"""));
    }

    [Fact]
    public void EmptyProjectAndNonFiniteElevationAreRejected()
    {
        var empty = ProjectProfileValidator.Validate(Profile() with { Stories = [] });
        var invalid = ProjectProfileValidator.Validate(Profile() with { Stories = [new("A", double.NaN, "PROVISIONAL")] });
        Assert.NotEmpty(empty.Errors);
        Assert.NotEmpty(invalid.Errors);
    }
}