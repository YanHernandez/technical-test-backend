using Module.Images;

namespace Module.Properties;

public class OwnerMap
{
    public static OwnerModel EntityToModel(Owner owner)
    {
        return new OwnerModel
        {
            IdOwner = owner.IdOwner,
            Name = owner.Name,
            Address = owner.Address,
            Photo = ImageMap.EntityToModel(owner.Photo),
            Birthday = owner.Birthday
        };
    }

    public static Owner ModelToEntity(OwnerModel ownerModel)
    {
        return new Owner(
            ownerModel.IdOwner ?? string.Empty,
            ownerModel.Name,
            ownerModel.Address,
            ImageMap.ModelToEntity(ownerModel.Photo),
            ownerModel.Birthday
        );
    }

    public static OwnerModel CreateToModel(CreateOwner ownerDto, string imageId)
    {
        return new OwnerModel
        {
            Name = ownerDto.Name,
            Address = ownerDto.Address,
            ImageId = imageId,
            Birthday = ownerDto.Birthday
        };
    }
}