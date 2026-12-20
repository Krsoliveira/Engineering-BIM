using EngineeringBim.Application.Features.ModelInspection;
using Xunit;

namespace EngineeringBim.Architecture.Tests;

public sealed class ModelInfoBoundaryTests
{
    [Fact]
    public void SnapshotExposesOnlyApprovedScalarFields()
    {
        var fields = typeof(ModelInfo).GetProperties().ToDictionary(p => p.Name, p => p.PropertyType);
        Assert.Equal(5, fields.Count);
        Assert.Equal(typeof(string), fields["DocumentTitle"]);
        Assert.Equal(typeof(string), fields["RevitVersion"]);
        Assert.Equal(typeof(string), fields["RevitBuild"]);
        Assert.Equal(typeof(bool), fields["IsFamilyDocument"]);
        Assert.Equal(typeof(bool), fields["IsWorkshared"]);
    }

    [Fact]
    public void ReaderContractRequiresNoHostObject()
    {
        var method = Assert.Single(typeof(IModelInfoReader).GetMethods());
        Assert.Empty(method.GetParameters());
        Assert.Equal(typeof(ModelInfo), method.ReturnType);
        Assert.Equal(typeof(IModelInfoReader),
            Assert.Single(Assert.Single(typeof(GetModelInfoHandler).GetConstructors()).GetParameters()).ParameterType);
    }
}
