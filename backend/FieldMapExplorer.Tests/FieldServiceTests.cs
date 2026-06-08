using AutoMapper;
using FieldMapExplorer.Api.Data;
using FieldMapExplorer.Api.DTOs;
using FieldMapExplorer.Api.Entities;
using FieldMapExplorer.Api.Mapping;
using FieldMapExplorer.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;

namespace FieldMapExplorer.Tests;

public class FieldServiceTests
{
    private static FieldDbContext CreateContext(string dbName)
    {
        var opts = new DbContextOptionsBuilder<FieldDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;
        return new FieldDbContext(opts);
    }

    private static IMapper CreateMapper()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<FieldMappingProfile>());
        return config.CreateMapper();
    }

    private static async Task SeedTestDataAsync(FieldDbContext context)
    {
        context.Fields.AddRange(
            new Field { Id = 1, Name = "Sonnenfeld", CropType = "Corn", Status = "Active", Latitude = 48.45, Longitude = 11.07, AreaInHectares = 10, LastUpdated = DateTime.UtcNow },
            new Field { Id = 2, Name = "Weizenacker", CropType = "Wheat", Status = "Harvested", Latitude = 48.50, Longitude = 11.10, AreaInHectares = 8, LastUpdated = DateTime.UtcNow },
            new Field { Id = 3, Name = "Rübenfeld", CropType = "Sugar beet", Status = "Active", Latitude = 48.40, Longitude = 11.05, AreaInHectares = 15, LastUpdated = DateTime.UtcNow },
            new Field { Id = 4, Name = "Gerstenwiese", CropType = "Barley", Status = "Planned", Latitude = 48.55, Longitude = 11.20, AreaInHectares = 5, LastUpdated = DateTime.UtcNow }
        );
        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task GetFieldsAsync_NoFilters_ReturnsAllFields()
    {
        await using var ctx = CreateContext(nameof(GetFieldsAsync_NoFilters_ReturnsAllFields));
        await SeedTestDataAsync(ctx);
        var service = new FieldService(ctx, CreateMapper(), NullLogger<FieldService>.Instance);

        var result = await service.GetFieldsAsync(new FieldQueryDto());

        Assert.Equal(4, result.Count);
    }

    [Fact]
    public async Task GetFieldsAsync_SearchFilter_ReturnsmatchingFields()
    {
        await using var ctx = CreateContext(nameof(GetFieldsAsync_SearchFilter_ReturnsmatchingFields));
        await SeedTestDataAsync(ctx);
        var service = new FieldService(ctx, CreateMapper(), NullLogger<FieldService>.Instance);

        var result = await service.GetFieldsAsync(new FieldQueryDto { Search = "sonnen" });

        Assert.Single(result);
        Assert.Equal("Sonnenfeld", result[0].Name);
    }

    [Fact]
    public async Task GetFieldsAsync_CropTypeFilter_ReturnsOnlyMatchingCropType()
    {
        await using var ctx = CreateContext(nameof(GetFieldsAsync_CropTypeFilter_ReturnsOnlyMatchingCropType));
        await SeedTestDataAsync(ctx);
        var service = new FieldService(ctx, CreateMapper(), NullLogger<FieldService>.Instance);

        var result = await service.GetFieldsAsync(new FieldQueryDto { CropType = "Wheat" });

        Assert.Single(result);
        Assert.Equal("Wheat", result[0].CropType);
    }

    [Fact]
    public async Task GetFieldsAsync_StatusFilter_ReturnsOnlyActiveFields()
    {
        await using var ctx = CreateContext(nameof(GetFieldsAsync_StatusFilter_ReturnsOnlyActiveFields));
        await SeedTestDataAsync(ctx);
        var service = new FieldService(ctx, CreateMapper(), NullLogger<FieldService>.Instance);

        var result = await service.GetFieldsAsync(new FieldQueryDto { Status = "Active" });

        Assert.Equal(2, result.Count);
        Assert.All(result, f => Assert.Equal("Active", f.Status));
    }

    [Fact]
    public async Task GetFieldsAsync_BoundingBox_ReturnsOnlyFieldsInsideBox()
    {
        await using var ctx = CreateContext(nameof(GetFieldsAsync_BoundingBox_ReturnsOnlyFieldsInsideBox));
        await SeedTestDataAsync(ctx);
        var service = new FieldService(ctx, CreateMapper(), NullLogger<FieldService>.Instance);

        // Box covers only fields with lat 48.40-48.51, lng 11.04-11.12
        var result = await service.GetFieldsAsync(new FieldQueryDto
        {
            MinLat = 48.39, MaxLat = 48.51,
            MinLng = 11.04, MaxLng = 11.12
        });

        Assert.Equal(3, result.Count); // Sonnenfeld, Weizenacker, Rübenfeld
    }
}
