namespace Module.PropertiesTrace;

public class PropertyTraceSaveUseCase
{
    PropertyTraceGateway _propertyTraceGateway;

    public PropertyTraceSaveUseCase(PropertyTraceGateway propertyTraceGateway)
    {
        _propertyTraceGateway = propertyTraceGateway;
    }

    public virtual async Task<PropertyTrace> Invoke(CreatePropertyTrace property)
    {
        var propertyTraceId = await _propertyTraceGateway.Save(property);
        var propertyTrace = await _propertyTraceGateway.GetById(propertyTraceId);
        return propertyTrace;
    }
}
