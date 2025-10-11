using AutoMapper;

namespace Module.Seeds;

public class SeedProfile : Profile
{
    public SeedProfile()
    {
        CreateMap<SeedRequestDto, SeedRequest>();
        CreateMap<SeedResponse, SeedResponseDto>();
    }
}
