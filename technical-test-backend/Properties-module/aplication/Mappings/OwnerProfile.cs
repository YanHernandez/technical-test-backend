using AutoMapper;
using Module.Properties;

public class OwnerProfile : Profile
{
    public OwnerProfile()
    {
        CreateMap<CreateOwner, CreateOwnerDto>();
        CreateMap<CreateOwnerDto, CreateOwner>();
    }
}
