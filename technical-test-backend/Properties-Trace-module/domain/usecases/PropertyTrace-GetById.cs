namespace Module.PropertiesTrace;

public class PropertyTraceGetByIdUseCase
{
    PropertyTraceGateway _propertyTraceGateway;

    public PropertyTraceGetByIdUseCase(PropertyTraceGateway propertyTraceGateway)
    {
        _propertyTraceGateway = propertyTraceGateway;
    }

    public virtual Task<PropertyTrace> Invoke(string idPropertyTrace)
    {
        return _propertyTraceGateway.GetById(idPropertyTrace);
    }
}
