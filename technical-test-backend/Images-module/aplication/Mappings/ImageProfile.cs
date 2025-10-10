using AutoMapper;

namespace Module.Images;

public class ImageProfile : Profile
{
    public ImageProfile()
    {
        CreateMap<Image, ImageDto>();
        CreateMap<ImageDto, Image>();
    }
}
