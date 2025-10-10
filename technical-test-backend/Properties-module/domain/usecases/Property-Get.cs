

namespace Module.Properties;

public class PropertyGetUseCase
{
    PropertyGateway _propertyGateway;

    public PropertyGetUseCase(PropertyGateway propertyGateway)
    {
        _propertyGateway = propertyGateway;
    }


    public virtual Task<Property> Invoke(string id)
    {
        return _propertyGateway.Get(id);
    }
}