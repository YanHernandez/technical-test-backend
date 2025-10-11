using Bogus;
using Module.Properties;

namespace Module.Seeds;

public class SeedService : SeedGateway
{
    private readonly PropertySaveUseCase _propertySaveUseCase;
    private readonly ILogger<SeedService> _logger;
    private readonly Random _random;

    public SeedService(PropertySaveUseCase propertySaveUseCase, ILogger<SeedService> logger)
    {
        _propertySaveUseCase = propertySaveUseCase;
        _logger = logger;
        _random = new Random();
    }

    public override async Task<SeedResponse> GenerateProperties(int count)
    {
        _logger.LogInformation($"Starting generation of {count} fake properties");

        var propertyFaker = new Faker<CreateProperty>()
            .RuleFor(p => p.Name, f => f.Company.CompanyName() + " " + f.Address.BuildingNumber())
            .RuleFor(p => p.Address, f => f.Address.FullAddress())
            .RuleFor(p => p.Price, f => f.Finance.Amount(50000, 5000000))
            .RuleFor(p => p.CodeInternal, f => "PROP-" + f.Random.AlphaNumeric(8).ToUpper())
            .RuleFor(
                p => p.Description,
                f =>
                    PropertyDescriptions.Descriptions[
                        _random.Next(PropertyDescriptions.Descriptions.Length)
                    ]
            )
            .RuleFor(p => p.Year, f => f.Date.Between(new DateTime(1950, 1, 1), DateTime.Now).Year)
            .RuleFor(p => p.SqFt, f => f.Random.Decimal(500, 10000))
            .RuleFor(
                p => p.Owner,
                f => new CreateOwner
                {
                    Name = f.Name.FullName(),
                    Address = f.Address.FullAddress(),
                    Photo = GenerateImage("owner.webp"),
                    Birthday = f.Date.Past(50, DateTime.Now.AddYears(-18)),
                }
            )
            .RuleFor(p => p.File, f => GenerateImage("property.webp"));

        int successCount = 0;
        var errors = new List<string>();

        for (int i = 0; i < count; i++)
        {
            try
            {
                var fakeProperty = propertyFaker.Generate();
                await _propertySaveUseCase.Invoke(fakeProperty);
                successCount++;

                if ((i + 1) % 10 == 0)
                {
                    _logger.LogInformation($"Progress: {i + 1}/{count} properties created");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating property {i + 1}: {ex.Message}");
                errors.Add($"Property {i + 1}: {ex.Message}");
            }
        }

        _logger.LogInformation(
            $"Completed: {successCount}/{count} properties created successfully"
        );

        return new SeedResponse
        {
            PropertiesCreated = successCount,
            Message =
                errors.Count > 0
                    ? $"Created {successCount} properties with {errors.Count} errors"
                    : $"Successfully created {successCount} properties",
        };
    }

    private IFormFile GenerateImage(string path)
    {
        var absolutePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", path);
        Console.WriteLine($"Image path: {absolutePath}");
        if (!File.Exists(absolutePath))
        {
            throw new FileNotFoundException($"Image file not found at path: {absolutePath}");
        }

        var fileBytes = File.ReadAllBytes(absolutePath);
        var stream = new MemoryStream(fileBytes);
        var fileName = Path.GetFileName(absolutePath);
        var contentType = GetContentType(fileName);

        return new FormFile(stream, 0, fileBytes.Length, "file", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType,
        };
    }

    private string GetContentType(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".gif" => "image/gif",
            ".webp" => "image/webp",
            ".bmp" => "image/bmp",
            _ => "application/octet-stream",
        };
    }
}
