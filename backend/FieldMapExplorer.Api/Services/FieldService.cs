using AutoMapper;
using AutoMapper.QueryableExtensions;
using FieldMapExplorer.Api.Data;
using FieldMapExplorer.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace FieldMapExplorer.Api.Services;

public class FieldService(FieldDbContext dbContext, IMapper mapper, ILogger<FieldService> logger) : IFieldService
{
    public async Task<IReadOnlyList<FieldDto>> GetFieldsAsync(FieldQueryDto query)
    {
        logger.LogInformation("Querying fields with filters: {@Query}", query);

        var q = dbContext.Fields.AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(f => f.Name.ToLower().Contains(query.Search.ToLower()));

        if (!string.IsNullOrWhiteSpace(query.CropType))
            q = q.Where(f => f.CropType == query.CropType);

        if (!string.IsNullOrWhiteSpace(query.Status))
            q = q.Where(f => f.Status == query.Status);

        // Bounding box filter — only applied when all four coordinates are provided
        if (query.MinLat.HasValue && query.MinLng.HasValue &&
            query.MaxLat.HasValue && query.MaxLng.HasValue)
        {
            q = q.Where(f =>
                f.Latitude >= query.MinLat.Value &&
                f.Latitude <= query.MaxLat.Value &&
                f.Longitude >= query.MinLng.Value &&
                f.Longitude <= query.MaxLng.Value);
        }

        var results = await q
            .OrderBy(f => f.Name)
            .ProjectTo<FieldDto>(mapper.ConfigurationProvider)
            .ToListAsync();

        logger.LogInformation("Returning {Count} fields", results.Count);
        return results;
    }
}
