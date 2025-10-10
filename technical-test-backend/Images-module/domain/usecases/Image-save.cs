

namespace Module.Images;

public class ImageSaveUseCase
{
    ImageGateway _imageGateway;

    public ImageSaveUseCase(ImageGateway imageGateway)
    {
        _imageGateway = imageGateway;
    }

    public virtual Task<Image> Invoke(IFormFile image)
    {
        return _imageGateway.Save(image);
    }
}