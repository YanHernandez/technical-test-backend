namespace Module.Images;

public class ImageMap
{
    public static ImageModel EntityToModel(Image image)
    {
        return new ImageModel
        {
            IdImage = image.IdImage,
            File = image.File,
            Enabled = image.Enabled,
        };
    }

    public static Image ModelToEntity(ImageModel imageModel)
    {
        return new Image(
            imageModel.IdImage ?? string.Empty,
            imageModel.File,
            imageModel.Enabled
        );
    }

    public static ImageModel CreateToModel(string file)
    {
        return new ImageModel
        {
            File = file,
            Enabled = true
        };
    }

}