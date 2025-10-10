

namespace Module.Properties;

public class PropertyDeleteUseCase
{
    PropertyGateway _propertyGateway;

    public PropertyDeleteUseCase(PropertyGateway propertyGateway)
    {
        _propertyGateway = propertyGateway;
    }

    public virtual Task<Property> Invoke(string id)
    {
        return _propertyGateway.Delete(id);
    }
}