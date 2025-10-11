using Module.Images;
using Module.Properties;
using Module.PropertiesTrace;
using Module.Seeds;
using technical_test_backend.Common;

public class InjectionDependences
{
    public static void RegisterServices(IServiceCollection services)
    {
        // AutoMapper
        services.AddAutoMapper(typeof(PropertyProfile).Assembly);
        services.AddAutoMapper(typeof(OwnerProfile).Assembly);
        services.AddAutoMapper(typeof(PropertyTraceProfile).Assembly);
        services.AddAutoMapper(typeof(ImageProfile).Assembly);
        services.AddAutoMapper(typeof(SeedProfile).Assembly);

        services.AddScoped<IResponseService, ResponseService>();

        // UseCases Property
        services.AddScoped<PropertySaveUseCase>();
        services.AddScoped<PropertyGetUseCase>();
        services.AddScoped<PropertyGetAllUseCase>();
        services.AddScoped<PropertyGetByIdUseCase>();
        services.AddScoped<PropertyUpdateUseCase>();
        services.AddScoped<PropertyDeleteUseCase>();
        services.AddScoped<PropertyGateway, PropertyMongoService>();

        // UseCases Image
        services.AddScoped<ImageSaveUseCase>();
        services.AddScoped<ImageGetUseCase>();
        services.AddScoped<ImageGateway, ImageMongoService>();
        // UseCases Buket
        services.AddScoped<BuketSaveUseCase>();
        services.AddScoped<BuketDeleteUseCase>();
        services.AddScoped<BuketGetUseCase>();
        services.AddScoped<BuketGateway, BuketLocalService>();

        // UseCases Property Trace
        services.AddScoped<PropertyTraceSaveUseCase>();
        services.AddScoped<PropertyTraceGetByIdUseCase>();
        services.AddScoped<PropertyTraceUpdateUseCase>();
        services.AddScoped<PropertyTraceDeleteUseCase>();
        services.AddScoped<PropertyTraceGateway, PropertyTraceMongoService>();

        // UseCases Seeds
        services.AddScoped<SeedGenerateUseCase>();
        services.AddScoped<SeedGateway, SeedService>();
    }
}
