

namespace Module.Images;

public class BuketSaveUseCase
{
    BuketGateway _buketGateway;

    public BuketSaveUseCase(BuketGateway buketGateway)
    {
        _buketGateway = buketGateway;
    }

    public virtual Task<string> Invoke(IFormFile file)
    {
        return _buketGateway.Save(file);
    }
}