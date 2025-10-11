namespace Module.Images;

public class BuketLocalService : BuketGateway
{
    private readonly string _imageFolder;
    private readonly string _bucket;
    private readonly string _folder;

    public BuketLocalService(string bucket = "wwwroot", string folder = "images")
    {
        _bucket = bucket;
        _folder = folder;
        _imageFolder = Path.Combine(Directory.GetCurrentDirectory(), bucket, folder);
        if (!Directory.Exists(_imageFolder))
        {
            Directory.CreateDirectory(_imageFolder);
        }
    }

    public override async Task<string> Save(IFormFile file)
    {
        if (file == null || file.Length == 0)
            throw new ArgumentException("Archivo no válido");

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(_imageFolder, fileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Retorna la ruta relativa para acceder a la imagen
        var relativePath = Path.Combine(_folder, fileName).Replace("\\", "/");
        return $"/{relativePath}";
    }

    public override Task Delete(string path)
    {
        var fileName = Path.GetFileName(path);
        var filePath = Path.Combine(_imageFolder, fileName);

        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }
        else
        {
            throw new ArgumentException("Ruta no válida");
        }
        return Task.CompletedTask;
    }

    public override Task<byte[]> Get(string path)
    {
        var fileName = Path.GetFileName(path);
        var filePath = Path.Combine(_imageFolder, fileName);

        if (File.Exists(filePath))
        {
            return Task.FromResult(File.ReadAllBytes(filePath));
        }
        else
        {
            throw new ArgumentException("Ruta no válida");
        }
    }
}
