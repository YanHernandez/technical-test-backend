namespace Module.PropertiesTrace;

public class PropertyTraceDeleteUseCase
{
    PropertyTraceGateway _propertyTraceGateway;

    public PropertyTraceDeleteUseCase(PropertyTraceGateway propertyTraceGateway)
    {
        _propertyTraceGateway = propertyTraceGateway;
    }

    public virtual Task<PropertyTrace> Invoke(string idPropertyTrace)
    {
        return _propertyTraceGateway.Delete(idPropertyTrace);
    }
}
