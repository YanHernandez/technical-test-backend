

namespace Module.Images;

abstract public class ImageGateway
{
    abstract public Task<Image> Save(IFormFile image);
    abstract public Task Delete(string idImage);
    abstract public Task<Image> Get(string idImage);
}