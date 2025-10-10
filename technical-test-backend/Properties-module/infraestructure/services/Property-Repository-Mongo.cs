using Microsoft.Extensions.Options;
using Module.Images;
using MongoDB.Bson;
using MongoDB.Driver;
using technical_test_backend.Common;

namespace Module.Properties;

public class PropertyMongoService : PropertyGateway
{
    private readonly IMongoCollection<PropertyModel> _protertiesCollection;
    private readonly IMongoCollection<OwnerModel> _ownersCollection;
    private readonly ImageSaveUseCase _imageSaveUseCase;
    private readonly ImageGetUseCase _imageGetUseCase;

    private readonly ILogger<PropertyMongoService> _logger;

    public PropertyMongoService(
        ILogger<PropertyMongoService> logger,
        ImageSaveUseCase imageSaveUseCase,
        ImageGetUseCase imageGetUseCase,
        IOptions<StoreDatabaseSettings> propertiesStoreDatabaseSettings
    )
    {
        _logger = logger;
        _imageSaveUseCase = imageSaveUseCase;
        _imageGetUseCase = imageGetUseCase;
        var mongoClient = new MongoClient(propertiesStoreDatabaseSettings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(
            propertiesStoreDatabaseSettings.Value.DatabaseName
        );

        _protertiesCollection = mongoDatabase.GetCollection<PropertyModel>(
            propertiesStoreDatabaseSettings.Value.PropertyCollectionName
        );

        _ownersCollection = mongoDatabase.GetCollection<OwnerModel>(
            propertiesStoreDatabaseSettings.Value.OwnerCollectionName
        );
    }

    // Constructor para testing que permite inyectar las colecciones directamente
    public PropertyMongoService(
        IMongoCollection<PropertyModel> propertiesCollection,
        IMongoCollection<OwnerModel> ownersCollection,
        ImageSaveUseCase imageSaveUseCase,
        ImageGetUseCase imageGetUseCase,
        ILogger<PropertyMongoService> logger
    )
    {
        _protertiesCollection = propertiesCollection;
        _ownersCollection = ownersCollection;
        _imageSaveUseCase = imageSaveUseCase;
        _imageGetUseCase = imageGetUseCase;
        _logger = logger;
    }

    public override async Task<Property> Get(string id)
    {
        _logger.LogInformation($"Searching for property with ID: {id}");

        var pipeline = new BsonDocument[]
        {
            new BsonDocument("$match", new BsonDocument { { "_id", ObjectId.Parse(id) } }),
            new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                    { "OwnerObjectId", new BsonDocument("$toObjectId", "$OwnerId") },
                    { "ImageObjectId", new BsonDocument("$toObjectId", "$ImageId") },
                }
            ),
            new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                    { "from", "Owners" },
                    { "localField", "OwnerObjectId" },
                    { "foreignField", "_id" },
                    { "as", "owner" },
                }
            ),
            new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                    { "from", "Images" },
                    { "localField", "ImageObjectId" },
                    { "foreignField", "_id" },
                    { "as", "image" },
                }
            ),
            new BsonDocument(
                "$unwind",
                new BsonDocument { { "path", "$owner" }, { "preserveNullAndEmptyArrays", false } }
            ),
            new BsonDocument(
                "$unwind",
                new BsonDocument { { "path", "$image" }, { "preserveNullAndEmptyArrays", false } }
            ),
            // Lookup para la foto del owner
            new BsonDocument(
                "$addFields",
                new BsonDocument
                {
                    { "owner.PhotoObjectId", new BsonDocument("$toObjectId", "$owner.ImageId") },
                }
            ),
            new BsonDocument(
                "$lookup",
                new BsonDocument
                {
                    { "from", "Images" },
                    { "localField", "owner.PhotoObjectId" },
                    { "foreignField", "_id" },
                    { "as", "owner.image" },
                }
            ),
            new BsonDocument(
                "$unwind",
                new BsonDocument
                {
                    { "path", "$owner.image" },
                    { "preserveNullAndEmptyArrays", false },
                }
            ),
        };

        PropertyModel property = await _protertiesCollection
            .Aggregate<PropertyModel>(pipeline)
            .FirstOrDefaultAsync();
        if (property == null)
        {
            _logger.LogWarning($"Property with ID {id} not found");
            throw new NotFoundException("Property", id);
        }

        _logger.LogInformation($"Property found: {property.IdProperty}");
        return PropertyMap.ToEntity(property);
    }

    public override async Task<string> Save(CreateProperty createPrpertyDto)
    {
        var imagePhotoOwner = await _imageSaveUseCase.Invoke(createPrpertyDto.Owner.Photo);

        OwnerModel newOwner = OwnerMap.CreateToModel(
            createPrpertyDto.Owner,
            imagePhotoOwner.IdImage
        );
        await _ownersCollection.InsertOneAsync(newOwner);
        _logger.LogInformation($"Owner created with ID: {newOwner.IdOwner}");

        var image = await _imageSaveUseCase.Invoke(createPrpertyDto.File);
        _logger.LogInformation($"Image created with ID: {image.IdImage}");

        PropertyModel newProperty = PropertyMap.CreateToModel(
            createPrpertyDto,
            newOwner.IdOwner,
            image.IdImage
        );
        await _protertiesCollection.InsertOneAsync(newProperty);

        _logger.LogInformation($"Property created with ID: {newProperty.IdProperty}");

        return newProperty.IdProperty;
    }

    public override async Task Update(string id, UpdateProperty updatePropertyDto)
    {
        PropertyModel existingProperty = await _protertiesCollection
            .Find(x => x.IdProperty == id)
            .FirstOrDefaultAsync();
        if (existingProperty == null)
        {
            throw new NotFoundException("Property", id);
        }

        await _protertiesCollection.ReplaceOneAsync(x => x.IdProperty == id, existingProperty);
    }

    public override async Task<Property> Delete(string id)
    {
        var property = await _protertiesCollection
            .Find(x => x.IdProperty == id)
            .FirstOrDefaultAsync();
        if (property == null)
        {
            throw new NotFoundException("Property", id);
        }
        await _protertiesCollection.DeleteOneAsync(x => x.IdProperty == id);
        return PropertyMap.ToEntity(property);
    }

    public override async Task<PaginatedResponse<Property>> GetAll(PropertyFilter filter)
    {
        _logger.LogInformation("Executing filtered property query with pagination");

        // Construir el filtro de MongoDB usando BsonDocument directamente
        var matchFilter = new BsonDocument();

        // Aplicar filtros
        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            matchFilter.Add(
                "Name",
                new BsonDocument("$regex", new BsonRegularExpression(filter.Name, "i"))
            );
        }

        if (!string.IsNullOrWhiteSpace(filter.Address))
        {
            matchFilter.Add(
                "Address",
                new BsonDocument("$regex", new BsonRegularExpression(filter.Address, "i"))
            );
        }

        if (!string.IsNullOrWhiteSpace(filter.CodeInternal))
        {
            matchFilter.Add(
                "CodeInternal",
                new BsonDocument("$regex", new BsonRegularExpression(filter.CodeInternal, "i"))
            );
        }

        if (filter.MinPrice.HasValue || filter.MaxPrice.HasValue)
        {
            var priceFilter = new BsonDocument();
            if (filter.MinPrice.HasValue)
                priceFilter.Add("$gte", filter.MinPrice.Value);
            if (filter.MaxPrice.HasValue)
                priceFilter.Add("$lte", filter.MaxPrice.Value);
            matchFilter.Add("Price", priceFilter);
        }

        if (filter.MinYear.HasValue || filter.MaxYear.HasValue)
        {
            var yearFilter = new BsonDocument();
            if (filter.MinYear.HasValue)
                yearFilter.Add("$gte", filter.MinYear.Value);
            if (filter.MaxYear.HasValue)
                yearFilter.Add("$lte", filter.MaxYear.Value);
            matchFilter.Add("Year", yearFilter);
        }

        // Construir el pipeline de agregación con filtros
        var pipeline = new List<BsonDocument>();

        if (matchFilter.ElementCount > 0)
        {
            pipeline.Add(new BsonDocument("$match", matchFilter));
        }

        pipeline.AddRange(
            new[]
            {
                new BsonDocument(
                    "$addFields",
                    new BsonDocument
                    {
                        { "OwnerObjectId", new BsonDocument("$toObjectId", "$OwnerId") },
                        { "ImageObjectId", new BsonDocument("$toObjectId", "$ImageId") },
                    }
                ),
                new BsonDocument(
                    "$lookup",
                    new BsonDocument
                    {
                        { "from", "Owners" },
                        { "localField", "OwnerObjectId" },
                        { "foreignField", "_id" },
                        { "as", "owner" },
                    }
                ),
                new BsonDocument(
                    "$lookup",
                    new BsonDocument
                    {
                        { "from", "Images" },
                        { "localField", "ImageObjectId" },
                        { "foreignField", "_id" },
                        { "as", "image" },
                    }
                ),
                new BsonDocument(
                    "$unwind",
                    new BsonDocument
                    {
                        { "path", "$owner" },
                        { "preserveNullAndEmptyArrays", false },
                    }
                ),
                new BsonDocument(
                    "$unwind",
                    new BsonDocument
                    {
                        { "path", "$image" },
                        { "preserveNullAndEmptyArrays", false },
                    }
                ),
                new BsonDocument(
                    "$addFields",
                    new BsonDocument
                    {
                        {
                            "owner.PhotoObjectId",
                            new BsonDocument("$toObjectId", "$owner.ImageId")
                        },
                    }
                ),
                new BsonDocument(
                    "$lookup",
                    new BsonDocument
                    {
                        { "from", "Images" },
                        { "localField", "owner.PhotoObjectId" },
                        { "foreignField", "_id" },
                        { "as", "owner.image" },
                    }
                ),
                new BsonDocument(
                    "$unwind",
                    new BsonDocument
                    {
                        { "path", "$owner.image" },
                        { "preserveNullAndEmptyArrays", false },
                    }
                ),
            }
        );

        // Agregar ordenamiento si se especifica
        if (!string.IsNullOrWhiteSpace(filter.SortBy))
        {
            var sortDirection = filter.SortDirection.ToLower() == "desc" ? -1 : 1;
            pipeline.Add(new BsonDocument("$sort", new BsonDocument(filter.SortBy, sortDirection)));
        }

        // Contar total de documentos antes de la paginación
        var countPipeline = new List<BsonDocument>(pipeline);
        countPipeline.Add(new BsonDocument("$count", "total"));

        var countResult = await _protertiesCollection
            .Aggregate<BsonDocument>(countPipeline)
            .FirstOrDefaultAsync();
        long totalCount = countResult != null ? countResult["total"].ToInt64() : 0;

        // Agregar paginación
        pipeline.Add(new BsonDocument("$skip", filter.Skip));
        pipeline.Add(new BsonDocument("$limit", filter.PageSize));

        // Ejecutar la consulta
        var result = await _protertiesCollection.Aggregate<PropertyModel>(pipeline).ToListAsync();
        var properties = result.Select(p => PropertyMap.ToEntity(p)).ToList();

        _logger.LogInformation(
            $"Found {totalCount} properties matching filters, returning page {filter.PageNumber}"
        );

        return new PaginatedResponse<Property>(
            properties,
            totalCount,
            filter.PageNumber,
            filter.PageSize
        );
    }

    public override async Task<Property> GetById(string id)
    {
        var property = await _protertiesCollection
            .Find(x => x.IdProperty == id)
            .FirstOrDefaultAsync();
        if (property == null)
        {
            throw new NotFoundException("Property", id);
        }
        return PropertyMap.ToEntity(property);
    }
}
