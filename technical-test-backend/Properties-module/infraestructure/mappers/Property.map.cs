using Module.Images;

namespace Module.Properties;

public class PropertyMap
{
    public static PropertyModel ToModel(Property property)
    {
        return new PropertyModel
        {
            IdProperty = property.IdProperty,
            Name = property.Name,
            Address = property.Address,
            Price = property.Price,
            CodeInternal = property.CodeInternal,
            Year = property.Year,
            Owner = OwnerMap.EntityToModel(property.Owner),
        };
    }

    public static Property ToEntity(PropertyModel propertyModel)
    {
        return new Property(
            propertyModel.IdProperty ?? string.Empty,
            propertyModel.Name,
            propertyModel.Address,
            propertyModel.Price,
            propertyModel.CodeInternal,
            propertyModel.Year,
            OwnerMap.ModelToEntity(propertyModel.Owner),
            ImageMap.ModelToEntity(propertyModel.Image)
        );
    }
    
    public static PropertyModel CreateToModel(CreateProperty propertyDto, string ownerId, string imageId)
    {
        return new PropertyModel
        {
            Name = propertyDto.Name,
            Address = propertyDto.Address,
            Price = propertyDto.Price,
            CodeInternal = propertyDto.CodeInternal,
            Year = propertyDto.Year,
            OwnerId = ownerId,
            ImageId = imageId
        };
    }
}