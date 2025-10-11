namespace Module.Images;

public abstract class BuketGateway
{
    public abstract Task<string> Save(IFormFile file);
    public abstract Task<byte[]> Get(string path);
    public abstract Task Delete(string path);
}
