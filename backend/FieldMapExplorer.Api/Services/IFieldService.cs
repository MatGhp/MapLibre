using FieldMapExplorer.Api.DTOs;

namespace FieldMapExplorer.Api.Services;

public interface IFieldService
{
    Task<IReadOnlyList<FieldDto>> GetFieldsAsync(FieldQueryDto query);
}
