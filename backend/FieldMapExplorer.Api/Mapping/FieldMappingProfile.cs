using AutoMapper;
using FieldMapExplorer.Api.DTOs;
using FieldMapExplorer.Api.Entities;

namespace FieldMapExplorer.Api.Mapping;

public class FieldMappingProfile : Profile
{
    public FieldMappingProfile()
    {
        CreateMap<Field, FieldDto>();
    }
}
