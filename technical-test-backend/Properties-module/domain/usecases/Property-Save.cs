

namespace Module.Properties;

public class PropertySaveUseCase
{
    PropertyGateway _propertyGateway;

    public PropertySaveUseCase(PropertyGateway propertyGateway)
    {
        _propertyGateway = propertyGateway;
    }


    public virtual async Task<Property> Invoke(CreateProperty createProperty)
    {
        var idProperty = await _propertyGateway.Save(createProperty);
        return await _propertyGateway.Get(idProperty);
    }
}