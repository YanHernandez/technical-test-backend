using technical_test_backend.Common;

namespace Module.Properties;

public abstract class PropertyGateway
{
    public abstract Task<string> Save(CreateProperty property);
    public abstract Task Update(string idProperty, UpdateProperty property);
    public abstract Task<Property> Delete(string idProperty);
    public abstract Task<Property> Get(string idProperty);
    public abstract Task<Property> GetById(string idProperty);
    public abstract Task<PaginatedResponse<Property>> GetAll(PropertyFilter filter);
}
