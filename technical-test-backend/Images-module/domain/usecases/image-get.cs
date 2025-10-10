

namespace Module.Images;

public class ImageGetUseCase
{
    ImageGateway _imageGateway;

    public ImageGetUseCase(ImageGateway imageGateway)
    {
        _imageGateway = imageGateway;
    }

    public virtual Task<Image> Invoke(string idImage)
    {
        return _imageGateway.Get(idImage);
    }
}