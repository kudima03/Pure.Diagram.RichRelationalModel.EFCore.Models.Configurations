using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.RichRelationalModel.EFCore.Models.Configurations.Tests;

public sealed record DiagramModelTests : IDisposable
{
    private readonly SqliteConnection _connection;

    private readonly System.Guid _typeId;

    private readonly System.Guid _diagramId;

    public DiagramModelTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
        _typeId = System.Guid.NewGuid();
        _diagramId = System.Guid.NewGuid();
        using DiagramDbContext context = NewContext();
        _ = context.Database.EnsureCreated();
    }

    [Fact]
    public void DiagramsHaveNoShadowProperties()
    {
        using DiagramDbContext context = NewContext();
        IEntityType entityType = context.Model.FindEntityType(
            typeof(DiagramEFCoreModel)
        )!;
        Assert.DoesNotContain(entityType.GetProperties(), p => p.IsShadowProperty());
    }

    [Fact]
    public void DiagramsHaveSingleForeignKeyToDiagramTypeOnTypeId()
    {
        using DiagramDbContext context = NewContext();
        IEntityType entityType = context.Model.FindEntityType(
            typeof(DiagramEFCoreModel)
        )!;
        IForeignKey fk = Assert.Single(entityType.GetForeignKeys());
        Assert.Equal(typeof(DiagramTypeEFCoreModel), fk.PrincipalEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(DiagramEFCoreModel.TypeId), fk.Properties[0].Name);
    }

    [Fact]
    public void DiagramTypeDeleteIsRestricted()
    {
        using DiagramDbContext context = NewContext();
        IEntityType entityType = context.Model.FindEntityType(
            typeof(DiagramEFCoreModel)
        )!;
        IForeignKey fk = Assert.Single(entityType.GetForeignKeys());
        Assert.True(fk.IsRequired);
        Assert.Equal(DeleteBehavior.Restrict, fk.DeleteBehavior);
    }

    [Fact]
    public void SeriesHaveNoShadowProperties()
    {
        using DiagramDbContext context = NewContext();
        IEntityType entityType = context.Model.FindEntityType(
            typeof(DiagramSeriesEFCoreModel)
        )!;
        Assert.DoesNotContain(entityType.GetProperties(), p => p.IsShadowProperty());
    }

    [Fact]
    public void SeriesHaveSingleForeignKeyToDiagramOnDiagramId()
    {
        using DiagramDbContext context = NewContext();
        IEntityType entityType = context.Model.FindEntityType(
            typeof(DiagramSeriesEFCoreModel)
        )!;
        IForeignKey fk = Assert.Single(entityType.GetForeignKeys());
        Assert.Equal(typeof(DiagramEFCoreModel), fk.PrincipalEntityType.ClrType);
        _ = Assert.Single(fk.Properties);
        Assert.Equal(nameof(DiagramSeriesEFCoreModel.DiagramId), fk.Properties[0].Name);
    }

    [Fact]
    public void SeriesAreCascadeDeletedWithDiagram()
    {
        using DiagramDbContext context = NewContext();
        IEntityType entityType = context.Model.FindEntityType(
            typeof(DiagramSeriesEFCoreModel)
        )!;
        IForeignKey fk = Assert.Single(entityType.GetForeignKeys());
        Assert.True(fk.IsRequired);
        Assert.Equal(DeleteBehavior.Cascade, fk.DeleteBehavior);
    }

    [Fact]
    public void SavedDiagramIsReadBackWithTypeAndSeries()
    {
        System.Guid seriesId = System.Guid.NewGuid();
        SaveTypeAndDiagram();
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Add(
                new DiagramSeriesEFCoreModel(
                    new Guid(seriesId),
                    new String("Label"),
                    new String("Source"),
                    new Guid(_diagramId),
                    new String("#A1B2C3")
                )
            );
            _ = context.SaveChanges();
        }
        using DiagramDbContext readContext = NewContext();
        DiagramEFCoreModel diagram = readContext
            .Set<DiagramEFCoreModel>()
            .Include(x => x.TypeNavigation)
            .Include(x => x.SeriesNavigation)
            .Single();
        DiagramSeriesEFCoreModel series = Assert.Single(diagram.SeriesNavigation);
        Assert.Equal(
            [
                _diagramId.ToString(),
                "Title",
                "Description",
                _typeId.ToString(),
                _typeId.ToString(),
                "Type",
                seriesId.ToString(),
                "Label",
                "Source",
                _diagramId.ToString(),
                "#A1B2C3",
            ],
            [
                diagram.Id.GuidValue.ToString(),
                diagram.Title.TextValue,
                diagram.Description.TextValue,
                diagram.TypeId.GuidValue.ToString(),
                diagram.TypeNavigation.Id.GuidValue.ToString(),
                diagram.TypeNavigation.Name.TextValue,
                series.Id.GuidValue.ToString(),
                series.Label.TextValue,
                series.Source.TextValue,
                series.DiagramId.GuidValue.ToString(),
                series.Color.TextValue,
            ]
        );
    }

    [Fact]
    public void UsedDiagramTypeCannotBeDeleted()
    {
        SaveTypeAndDiagram();
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Remove(
                new DiagramTypeEFCoreModel(new Guid(_typeId), new String("Type"))
            );
            _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        }
        Assert.Equal([1, 1], Counts());
    }

    [Fact]
    public void UsedDiagramTypeCannotBeDeletedWhileItsDiagramIsTracked()
    {
        SaveTypeAndDiagram();
        using (DiagramDbContext context = NewContext())
        {
            DiagramEFCoreModel diagram = context
                .Set<DiagramEFCoreModel>()
                .Include(x => x.TypeNavigation)
                .Single();
            _ = context.Remove(diagram.TypeNavigation);
            _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
        }
        Assert.Equal([1, 1], Counts());
    }

    [Fact]
    public void UnusedDiagramTypeCanBeDeleted()
    {
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Add(
                new DiagramTypeEFCoreModel(new Guid(_typeId), new String("Type"))
            );
            _ = context.SaveChanges();
        }
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Remove(
                new DiagramTypeEFCoreModel(new Guid(_typeId), new String("Type"))
            );
            _ = context.SaveChanges();
        }
        Assert.Equal([0, 0], Counts());
    }

    [Fact]
    public void DiagramTypeCanBeDeletedAfterItsDiagram()
    {
        SaveTypeAndDiagram();
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Remove(
                new DiagramEFCoreModel(
                    new Guid(_diagramId),
                    new String("Title"),
                    new String("Description"),
                    new Guid(_typeId)
                )
            );
            _ = context.Remove(
                new DiagramTypeEFCoreModel(new Guid(_typeId), new String("Type"))
            );
            _ = context.SaveChanges();
        }
        Assert.Equal([0, 0], Counts());
    }

    [Fact]
    public void DeletingDiagramDeletesItsSeriesAndKeepsItsType()
    {
        SaveTypeAndDiagram();
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Add(
                new DiagramSeriesEFCoreModel(
                    new Guid(),
                    new String("Label"),
                    new String("Source"),
                    new Guid(_diagramId),
                    new String("#A1B2C3")
                )
            );
            _ = context.SaveChanges();
        }
        using (DiagramDbContext context = NewContext())
        {
            _ = context.Remove(
                new DiagramEFCoreModel(
                    new Guid(_diagramId),
                    new String("Title"),
                    new String("Description"),
                    new Guid(_typeId)
                )
            );
            _ = context.SaveChanges();
        }
        using DiagramDbContext readContext = NewContext();
        Assert.Equal(
            [1, 0, 0],
            [
                readContext.Set<DiagramTypeEFCoreModel>().Count(),
                readContext.Set<DiagramEFCoreModel>().Count(),
                readContext.Set<DiagramSeriesEFCoreModel>().Count(),
            ]
        );
    }

    [Fact]
    public void DiagramWithUnknownTypeIsRejected()
    {
        using DiagramDbContext context = NewContext();
        _ = context.Add(
            new DiagramEFCoreModel(
                new Guid(_diagramId),
                new String("Title"),
                new String("Description"),
                new Guid(_typeId)
            )
        );
        _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    [Fact]
    public void DiagramTypeNamesAreUnique()
    {
        using DiagramDbContext context = NewContext();
        _ = context.Add(new DiagramTypeEFCoreModel(new Guid(), new String("Type")));
        _ = context.Add(new DiagramTypeEFCoreModel(new Guid(), new String("Type")));
        _ = Assert.Throws<DbUpdateException>(() => context.SaveChanges());
    }

    public void Dispose()
    {
        _connection.Dispose();
    }

    private void SaveTypeAndDiagram()
    {
        using DiagramDbContext context = NewContext();
        _ = context.Add(
            new DiagramTypeEFCoreModel(new Guid(_typeId), new String("Type"))
        );
        _ = context.Add(
            new DiagramEFCoreModel(
                new Guid(_diagramId),
                new String("Title"),
                new String("Description"),
                new Guid(_typeId)
            )
        );
        _ = context.SaveChanges();
    }

    private int[] Counts()
    {
        using DiagramDbContext context = NewContext();
        return
        [
            context.Set<DiagramTypeEFCoreModel>().Count(),
            context.Set<DiagramEFCoreModel>().Count(),
        ];
    }

    private DiagramDbContext NewContext()
    {
        return new DiagramDbContext(
            new DbContextOptionsBuilder<DiagramDbContext>().UseSqlite(_connection).Options
        );
    }

    private sealed class DiagramDbContext(DbContextOptions<DiagramDbContext> options)
        : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            _ = modelBuilder.ApplyConfiguration(new DiagramTypeConfiguration());
            _ = modelBuilder.ApplyConfiguration(new DiagramSeriesConfiguration());
            _ = modelBuilder.ApplyConfiguration(new DiagramConfiguration());
        }
    }
}
