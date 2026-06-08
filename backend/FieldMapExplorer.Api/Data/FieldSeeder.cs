using FieldMapExplorer.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace FieldMapExplorer.Api.Data;

/// <summary>
/// Seeds realistic agricultural demo data so the API returns meaningful results immediately.
/// </summary>
public static class FieldSeeder
{
    public static async Task SeedAsync(FieldDbContext context)
    {
        if (await context.Fields.AnyAsync()) return;

        var fields = new List<Field>
        {
            // Bavaria, Germany - Corn belt
            new() { Name = "Sonnenfeld Nord", CropType = "Corn", Status = "Active", Latitude = 48.4521, Longitude = 11.0762, AreaInHectares = 12.4, LastUpdated = DateTime.UtcNow.AddDays(-3) },
            new() { Name = "Bachwiese Süd", CropType = "Wheat", Status = "Harvested", Latitude = 48.4380, Longitude = 11.0912, AreaInHectares = 8.7, LastUpdated = DateTime.UtcNow.AddDays(-15) },
            new() { Name = "Bergfeld Ost", CropType = "Barley", Status = "Active", Latitude = 48.4612, Longitude = 11.1105, AreaInHectares = 6.2, LastUpdated = DateTime.UtcNow.AddDays(-1) },
            new() { Name = "Rübenacker West", CropType = "Sugar beet", Status = "Planned", Latitude = 48.4290, Longitude = 11.0540, AreaInHectares = 15.1, LastUpdated = DateTime.UtcNow.AddDays(-7) },
            new() { Name = "Rapshang", CropType = "Rapeseed", Status = "Active", Latitude = 48.4710, Longitude = 11.0340, AreaInHectares = 9.8, LastUpdated = DateTime.UtcNow.AddDays(-2) },

            // Cluster 2 - slightly north
            new() { Name = "Moosfeld", CropType = "Corn", Status = "Needs inspection", Latitude = 48.5010, Longitude = 11.1200, AreaInHectares = 11.0, LastUpdated = DateTime.UtcNow.AddDays(-20) },
            new() { Name = "Flurfeld Alpha", CropType = "Wheat", Status = "Active", Latitude = 48.5130, Longitude = 11.0890, AreaInHectares = 7.5, LastUpdated = DateTime.UtcNow.AddDays(-4) },
            new() { Name = "Flurfeld Beta", CropType = "Wheat", Status = "Harvested", Latitude = 48.5250, Longitude = 11.1010, AreaInHectares = 7.2, LastUpdated = DateTime.UtcNow.AddDays(-18) },
            new() { Name = "Zuckerrübe Ost", CropType = "Sugar beet", Status = "Active", Latitude = 48.5370, Longitude = 11.1340, AreaInHectares = 18.3, LastUpdated = DateTime.UtcNow.AddDays(-5) },
            new() { Name = "Gerstenfeld", CropType = "Barley", Status = "Planned", Latitude = 48.4850, Longitude = 11.1560, AreaInHectares = 5.6, LastUpdated = DateTime.UtcNow.AddDays(-10) },

            // Cluster 3 - south of Munich
            new() { Name = "Isar Süd", CropType = "Rapeseed", Status = "Harvested", Latitude = 48.3980, Longitude = 11.0410, AreaInHectares = 13.9, LastUpdated = DateTime.UtcNow.AddDays(-22) },
            new() { Name = "Wiesengrund", CropType = "Corn", Status = "Active", Latitude = 48.3850, Longitude = 11.0650, AreaInHectares = 10.5, LastUpdated = DateTime.UtcNow.AddDays(-6) },
            new() { Name = "Almfeld", CropType = "Barley", Status = "Active", Latitude = 48.3740, Longitude = 11.0870, AreaInHectares = 4.8, LastUpdated = DateTime.UtcNow.AddDays(-8) },
            new() { Name = "Herbstacker", CropType = "Wheat", Status = "Needs inspection", Latitude = 48.3620, Longitude = 11.0560, AreaInHectares = 9.1, LastUpdated = DateTime.UtcNow.AddDays(-30) },
            new() { Name = "Haferwiese", CropType = "Corn", Status = "Planned", Latitude = 48.3510, Longitude = 11.0280, AreaInHectares = 6.7, LastUpdated = DateTime.UtcNow.AddDays(-2) },

            // Cluster 4 - east
            new() { Name = "Ostacker I", CropType = "Sugar beet", Status = "Active", Latitude = 48.4420, Longitude = 11.2010, AreaInHectares = 20.2, LastUpdated = DateTime.UtcNow.AddDays(-1) },
            new() { Name = "Ostacker II", CropType = "Rapeseed", Status = "Active", Latitude = 48.4540, Longitude = 11.2230, AreaInHectares = 14.6, LastUpdated = DateTime.UtcNow.AddDays(-3) },
            new() { Name = "Steinfeld", CropType = "Wheat", Status = "Harvested", Latitude = 48.4680, Longitude = 11.2400, AreaInHectares = 8.0, LastUpdated = DateTime.UtcNow.AddDays(-14) },
            new() { Name = "Kernacker", CropType = "Corn", Status = "Needs inspection", Latitude = 48.4800, Longitude = 11.2590, AreaInHectares = 16.3, LastUpdated = DateTime.UtcNow.AddDays(-25) },
            new() { Name = "Rapsblüte Nord", CropType = "Rapeseed", Status = "Planned", Latitude = 48.4920, Longitude = 11.2760, AreaInHectares = 11.8, LastUpdated = DateTime.UtcNow.AddDays(-9) },
            new() { Name = "Fruchtfeld West", CropType = "Barley", Status = "Active", Latitude = 48.4100, Longitude = 11.1780, AreaInHectares = 7.9, LastUpdated = DateTime.UtcNow.AddDays(-4) },
            new() { Name = "Südwiese", CropType = "Sugar beet", Status = "Harvested", Latitude = 48.3900, Longitude = 11.1450, AreaInHectares = 12.1, LastUpdated = DateTime.UtcNow.AddDays(-19) },
        };

        context.Fields.AddRange(fields);
        await context.SaveChangesAsync();
    }
}
