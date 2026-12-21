using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Pure.Primitives.Abstractions.EFCore.Converters;
using Pure.Primitives.Abstractions.EFCore.ValueComparers;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record DiagramConfigurationTests
{
    private readonly IMutableEntityType _entityType;

    public DiagramConfigurationTests()
    {
        ModelBuilder modelBuilder = new ModelBuilder();
        _ = modelBuilder.Entity<DiagramTypeEFCoreModel>();
        _ = modelBuilder.Entity<DiagramSeriesEFCoreModel>();
        new DiagramConfiguration().Configure(modelBuilder.Entity<DiagramEFCoreModel>());
        _entityType = modelBuilder.Model.FindEntityType(typeof(DiagramEFCoreModel))!;
    }

    [Fact]
    public void HasPrimaryKeyOnId()
    {
        IMutableKey? pk = _entityType.FindPrimaryKey();
        Assert.NotNull(pk);
        _ = Assert.Single(pk.Properties);
        Assert.Equal(nameof(DiagramEFCoreModel.Id), pk.Properties[0].Name);
    }

    [Fact]
    public void IdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Id)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void IdValueGeneratedNever()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Id)
        )!;
        Assert.Equal(ValueGenerated.Never, property.ValueGenerated);
    }

    [Fact]
    public void IdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void IdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Id)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void TitleIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Title)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void TitleHasMaxLength64()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Title)
        )!;
        Assert.Equal(64, property.GetMaxLength());
    }

    [Fact]
    public void TitleHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Title)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void TitleHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Title)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void DescriptionIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Description)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void DescriptionHasNoMaxLength()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Description)
        )!;
        Assert.Null(property.GetMaxLength());
    }

    [Fact]
    public void DescriptionHasStringTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Description)
        )!;
        _ = Assert.IsType<StringTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void DescriptionHasStringValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.Description)
        )!;
        _ = Assert.IsType<StringValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void TypeIdIsRequired()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.TypeId)
        )!;
        Assert.False(property.IsNullable);
    }

    [Fact]
    public void TypeIdHasGuidTypeConverter()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.TypeId)
        )!;
        _ = Assert.IsType<GuidTypeConverter>(property.GetValueConverter());
    }

    [Fact]
    public void TypeIdHasGuidValueComparer()
    {
        IMutableProperty property = _entityType.FindProperty(
            nameof(DiagramEFCoreModel.TypeId)
        )!;
        _ = Assert.IsType<GuidValueComparer>(property.GetValueComparer());
    }

    [Fact]
    public void HasForeignKeyToDiagramTypeOnTypeId()
    {
        IMutableForeignKey fk = DiagramTypeForeignKey();
        Assert.Equal(typeof(DiagramTypeEFCoreModel), fk.PrincipalEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(DiagramEFCoreModel.TypeId), fk.Properties[0].Name);
    }

    [Fact]
    public void ForeignKeyToDiagramTypeIsNotUnique()
    {
        Assert.False(DiagramTypeForeignKey().IsUnique);
    }

    [Fact]
    public void ForeignKeyToDiagramTypeRestrictsDelete()
    {
        Assert.Equal(DeleteBehavior.Restrict, DiagramTypeForeignKey().DeleteBehavior);
    }

    [Fact]
    public void TypeNavigationUsesForeignKeyToDiagramType()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(DiagramEFCoreModel.TypeNavigation)
        )!;
        Assert.False(navigation.IsCollection);
        Assert.Same(DiagramTypeForeignKey(), navigation.ForeignKey);
    }

    [Fact]
    public void HasOneToManyRelationshipWithSeriesOnDiagramId()
    {
        IMutableNavigation navigation = _entityType.FindNavigation(
            nameof(DiagramEFCoreModel.SeriesNavigation)
        )!;
        IMutableForeignKey fk = navigation.ForeignKey;
        Assert.True(navigation.IsCollection);
        Assert.Equal(typeof(DiagramSeriesEFCoreModel), fk.DeclaringEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(DiagramSeriesEFCoreModel.DiagramId), fk.Properties[0].Name);
    }

    private IMutableForeignKey DiagramTypeForeignKey()
    {
        return Assert.Single(_entityType.GetForeignKeys(), fk =>
            fk.PrincipalEntityType.ClrType == typeof(DiagramTypeEFCoreModel)
        );
    }
}
