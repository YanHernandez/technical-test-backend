using AutoMapper;

namespace Module.PropertiesTrace;

public class PropertyTraceProfile : Profile
{
    public PropertyTraceProfile()
    {
        CreateMap<CreatePropertyTrace, CreatePropertyTraceDto>();
        CreateMap<CreatePropertyTraceDto, CreatePropertyTrace>();

        CreateMap<UpdatePropertyTrace, UpdatePropertyTraceDto>();
        CreateMap<UpdatePropertyTraceDto, UpdatePropertyTrace>();

        CreateMap<PropertyTrace, PropertyTraceDto>();
        CreateMap<PropertyTraceDto, PropertyTrace>();
    }
}
