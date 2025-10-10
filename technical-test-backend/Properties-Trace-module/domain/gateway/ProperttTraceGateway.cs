using technical_test_backend.Common;

namespace Module.PropertiesTrace;

public abstract class PropertyTraceGateway
{
    public abstract Task<string> Save(CreatePropertyTrace property);
    public abstract Task Update(string idPropertyTrace, UpdatePropertyTrace property);
    public abstract Task<PropertyTrace> Delete(string idPropertyTrace);
    public abstract Task<PropertyTrace> GetById(string idPropertyTrace);
}
