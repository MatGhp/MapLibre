namespace FieldMapExplorer.Api.Entities;

public class Field
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CropType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double AreaInHectares { get; set; }
    public DateTime LastUpdated { get; set; }
}
