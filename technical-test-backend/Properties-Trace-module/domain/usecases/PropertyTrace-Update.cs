namespace Module.PropertiesTrace;

public class PropertyTraceUpdateUseCase
{
    PropertyTraceGateway _propertyTraceGateway;

    public PropertyTraceUpdateUseCase(PropertyTraceGateway propertyTraceGateway)
    {
        _propertyTraceGateway = propertyTraceGateway;
    }

    public virtual Task Invoke(string idPropertyTrace, UpdatePropertyTrace property)
    {
        return _propertyTraceGateway.Update(idPropertyTrace, property);
    }
}
