using technical_test_backend.Common;

namespace Module.Properties;

/// <summary>
/// Caso de uso para obtener propiedades filtradas y paginadas
/// </summary>
public class PropertyGetAllUseCase
{
    private readonly PropertyGateway _propertyGateway;

    public PropertyGetAllUseCase(PropertyGateway propertyGateway)
    {
        _propertyGateway = propertyGateway;
    }

    public virtual Task<PaginatedResponse<Property>> Invoke(PropertyFilter filter)
    {
        return _propertyGateway.GetAll(filter);
    }
}
