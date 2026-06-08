using System.ComponentModel.DataAnnotations;

namespace FieldMapExplorer.Api.DTOs;

public class FieldQueryDto
{
    public string? Search { get; set; }
    public string? CropType { get; set; }
    public string? Status { get; set; }

    [Range(-90, 90)]
    public double? MinLat { get; set; }

    [Range(-180, 180)]
    public double? MinLng { get; set; }

    [Range(-90, 90)]
    public double? MaxLat { get; set; }

    [Range(-180, 180)]
    public double? MaxLng { get; set; }
}
