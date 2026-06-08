namespace FieldMapExplorer.Api.DTOs;

public record FieldDto(
    int Id,
    string Name,
    string CropType,
    string Status,
    double Latitude,
    double Longitude,
    double AreaInHectares,
    DateTime LastUpdated
);
