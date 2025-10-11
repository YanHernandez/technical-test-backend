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
            Description = property.Description,
            SqFt = property.SqFt,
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
            propertyModel.Description,
            propertyModel.Year,
            propertyModel.SqFt,
            OwnerMap.ModelToEntity(propertyModel.Owner),
            ImageMap.ModelToEntity(propertyModel.Image)
        );
    }

    public static PropertyModel CreateToModel(
        CreateProperty propertyDto,
        string ownerId,
        string imageId
    )
    {
        return new PropertyModel
        {
            Name = propertyDto.Name,
            Address = propertyDto.Address,
            Price = propertyDto.Price,
            CodeInternal = propertyDto.CodeInternal,
            Description = propertyDto.Description,
            Year = propertyDto.Year,
            SqFt = propertyDto.SqFt,
            OwnerId = ownerId,
            ImageId = imageId,
        };
    }
}
