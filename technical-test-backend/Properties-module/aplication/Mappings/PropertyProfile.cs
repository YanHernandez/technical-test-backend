using AutoMapper;
using technical_test_backend.Common;

namespace Module.Properties;

public class PropertyProfile : Profile
{
    public PropertyProfile()
    {
        CreateMap<CreateProperty, CreatePropertyDto>();
        CreateMap<CreatePropertyDto, CreateProperty>();
        CreateMap<UpdateProperty, UpdatePropertyDto>();
        CreateMap<UpdatePropertyDto, UpdateProperty>();

        CreateMap<Property, PropertyDto>()
            .ConstructUsing(src => new PropertyDto
            {
                IdProperty = src.IdProperty,
                Name = src.Name,
                Address = src.Address,
                Price = src.Price,
                CodeInternal = src.CodeInternal,
                Year = src.Year,
                ImageUrl = src.Image.File,
            });

        CreateMap<PropertyFilterDto, PropertyFilter>()
            .ConstructUsing(src => new PropertyFilter
            {
                Name = src.Name,
                Address = src.Address,
                MinPrice = src.MinPrice,
                MaxPrice = src.MaxPrice,
                MinYear = src.MinYear,
                MaxYear = src.MaxYear,
                CodeInternal = src.CodeInternal,
                PageNumber = src.PageNumber,
                PageSize = src.PageSize,
                Skip = src.Skip,
                SortBy = src.SortBy,
                SortDirection = src.SortDirection,
            });
    }
}
