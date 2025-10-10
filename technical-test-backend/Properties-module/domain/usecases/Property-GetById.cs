namespace Module.Properties;

public class PropertyGetByIdUseCase
{
    PropertyGateway _propertyGateway;

    public PropertyGetByIdUseCase(PropertyGateway propertyGateway)
    {
        _propertyGateway = propertyGateway;
    }

    public virtual Task<Property> Invoke(string id)
    {
        return _propertyGateway.GetById(id);
    }
}
