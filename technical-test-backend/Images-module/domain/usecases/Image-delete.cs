

namespace Module.Images;

public class ImageDeleteUseCase
{
    ImageGateway _imageGateway;

    public ImageDeleteUseCase(ImageGateway imageGateway)
    {
        _imageGateway = imageGateway;
    }

    public Task Invoke(string idImage)
    {
        return _imageGateway.Delete(idImage);
    }
}