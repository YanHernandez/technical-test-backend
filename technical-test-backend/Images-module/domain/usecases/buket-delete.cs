

namespace Module.Images;

public class BuketDeleteUseCase
{
    BuketGateway _buketGateway;

    public BuketDeleteUseCase(BuketGateway buketGateway)
    {
        _buketGateway = buketGateway;
    }

    public Task Invoke(string path)
    {
        return _buketGateway.Delete(path);
    }
}