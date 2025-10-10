using Microsoft.Extensions.Options;
using Module.Images;
using Module.Properties;
using MongoDB.Bson;
using MongoDB.Driver;
using technical_test_backend.Common;

namespace Module.PropertiesTrace;

public class PropertyTraceMongoService : PropertyTraceGateway
{
    private readonly IMongoCollection<PropertyTraceModel> _propertiesTraceCollection;
    private readonly PropertyGetByIdUseCase _propertyGetByIdUseCase;

    public PropertyTraceMongoService(
        IOptions<StoreDatabaseSettings> propertiesStoreDatabaseSettings,
        PropertyGetByIdUseCase propertyGetByIdUseCase
    )
    {
        _propertyGetByIdUseCase = propertyGetByIdUseCase;
        var mongoClient = new MongoClient(propertiesStoreDatabaseSettings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(
            propertiesStoreDatabaseSettings.Value.DatabaseName
        );

        _propertiesTraceCollection = mongoDatabase.GetCollection<PropertyTraceModel>(
            propertiesStoreDatabaseSettings.Value.PropertyCollectionName
        );
    }

    public override async Task<string> Save(CreatePropertyTrace createPropertyTrace)
    {
        await _propertyGetByIdUseCase.Invoke(createPropertyTrace.IdProperty);
        var newPropertyTrace = PropertyTraceMap.CreateToModel(createPropertyTrace);
        await _propertiesTraceCollection.InsertOneAsync(newPropertyTrace);
        return newPropertyTrace.IdPropertyTrace!;
    }

    public override async Task Update(
        string idPropertyTrace,
        UpdatePropertyTrace updatePropertyTrace
    )
    {
        PropertyTraceModel existingProperty = await _propertiesTraceCollection
            .Find(x => x.IdPropertyTrace == idPropertyTrace)
            .FirstOrDefaultAsync();
        if (existingProperty == null)
        {
            throw new NotFoundException("Property trace", idPropertyTrace);
        }
        await _propertiesTraceCollection.ReplaceOneAsync(
            Builders<PropertyTraceModel>.Filter.Eq("IdPropertyTrace", idPropertyTrace),
            existingProperty
        );
    }

    public override async Task<PropertyTrace> Delete(string idPropertyTrace)
    {
        var properyTrace = await GetById(idPropertyTrace);
        await _propertiesTraceCollection.DeleteOneAsync(
            Builders<PropertyTraceModel>.Filter.Eq("IdPropertyTrace", idPropertyTrace)
        );

        return properyTrace;
    }

    public override async Task<PropertyTrace> GetById(string idPropertyTrace)
    {
        var propertyTrace = await _propertiesTraceCollection
            .Find(x => x.IdPropertyTrace == idPropertyTrace)
            .FirstOrDefaultAsync();
        if (propertyTrace == null)
        {
            throw new NotFoundException("Property trace", idPropertyTrace);
        }
        return PropertyTraceMap.ToEntity(propertyTrace);
    }
}
