using Microsoft.Extensions.Options;
using Module.Images;
using MongoDB.Driver;

namespace Module.Properties;

public class ImageMongoService : ImageGateway
{
    public readonly IMongoCollection<ImageModel> _imagesCollection;
    private readonly BuketSaveUseCase _buketSaveUseCase;

    public ImageMongoService(IOptions<StoreDatabaseSettings> storeDatabaseSettings, BuketSaveUseCase buketSaveUseCase)
    {
        _buketSaveUseCase = buketSaveUseCase;
        var mongoClient = new MongoClient(
            storeDatabaseSettings.Value.ConnectionString);

        var mongoDatabase = mongoClient.GetDatabase(
       storeDatabaseSettings.Value.DatabaseName);

        _imagesCollection = mongoDatabase.GetCollection<ImageModel>(
            storeDatabaseSettings.Value.ImageCollectionName);
    }

    // Constructor para testing que permite inyectar la colección directamente
    public ImageMongoService(IMongoCollection<ImageModel> imagesCollection, BuketSaveUseCase buketSaveUseCase)
    {
        _imagesCollection = imagesCollection;
        _buketSaveUseCase = buketSaveUseCase;
    }

    public override async Task Delete(string idImage)
    {
        await _imagesCollection.DeleteOneAsync(x => x.IdImage == idImage);
    }

    public override async Task<Image> Get(string idImage)
    {
        ImageModel image = await _imagesCollection.Find(x => x.IdImage == idImage).FirstOrDefaultAsync();
        return ImageMap.ModelToEntity(image);
    }

    public override async Task<Image> Save(IFormFile image)
    {
        var url = await _buketSaveUseCase.Invoke(image);
        var newImage = ImageMap.CreateToModel(url);
        await _imagesCollection.InsertOneAsync(newImage);
        return ImageMap.ModelToEntity(newImage);
    }


}