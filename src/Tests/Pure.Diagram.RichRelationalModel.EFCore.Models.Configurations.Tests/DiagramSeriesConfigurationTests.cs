using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record DiagramSeriesConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public DiagramSeriesConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        new DiagramSeriesConfiguration().Configure(
            modelBuilder.Entity<DiagramSeriesEFCoreModel>()
        );
        _entityType = modelBuilder.Model.FindEntityType(
            typeof(DiagramSeriesEFCoreModel)
        )!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(DiagramSeriesEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void DiagramIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.DiagramId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void DiagramIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.DiagramId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void DiagramIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.DiagramId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void LabelIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Label)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void LabelHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Label)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void LabelHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Label)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void LabelHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Label)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void SourceIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Source)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void SourceHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Source)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void SourceHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Source)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void SourceHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Source)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void ColorIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Color)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void ColorHasMaxLength7()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Color)
        )!;
        Assert.Equal(7, property.GetMaxLength());
    }

    [Fact]
    public void ColorHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Color)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void ColorHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramSeriesEFCoreModel.Color)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }
}
