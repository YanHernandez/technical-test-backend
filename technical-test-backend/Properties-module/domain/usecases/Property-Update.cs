

namespace Module.Properties;

public class PropertyUpdateUseCase
{
    PropertyGateway _propertyGateway;

    public PropertyUpdateUseCase(PropertyGateway propertyGateway)
    {
        _propertyGateway = propertyGateway;
    }


    public virtual Task Invoke(string id, UpdateProperty updateProperty)
    {
        return _propertyGateway.Update(id, updateProperty);
    }
}