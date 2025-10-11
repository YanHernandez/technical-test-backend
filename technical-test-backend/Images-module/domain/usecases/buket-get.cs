namespace Module.Images;

public class BuketGetUseCase
{
    BuketGateway _buketGateway;

    public BuketGetUseCase(BuketGateway buketGateway)
    {
        _buketGateway = buketGateway;
    }

    public virtual Task<byte[]> Invoke(string path)
    {
        return _buketGateway.Get(path);
    }
}
