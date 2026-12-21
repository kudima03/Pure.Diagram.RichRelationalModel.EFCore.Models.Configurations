using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record DiagramTypeConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public DiagramTypeConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        new DiagramTypeConfiguration().Configure(
            modelBuilder.Entity<DiagramTypeEFCoreModel>()
        );
        _entityType = modelBuilder.Model.FindEntityType(typeof(DiagramTypeEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(DiagramTypeEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void NameIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Name)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void NameHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Name)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void NameHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void NameHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramTypeEFCoreModel.Name)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void NameHasUniqueIndex()
    {
        IMutableIndex? index = _entityType
            .GetIndexes()
            .FirstOrDefault(i =>
                i.Properties.Any(p => p.Name == nameof(DiagramTypeEFCoreModel.Name))
            );
        Assert.NotNull(index);
        _ = Assert.Single(index.Properties);
        Assert.True(index.IsUnique);
    }
}
