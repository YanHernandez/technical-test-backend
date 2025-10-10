

using System.ComponentModel.DataAnnotations;

namespace Module.Images;

public class Image
{
    public string IdImage { get; set; }
    public string File { get; set; }
    public bool Enabled { get; set; }

    public Image(string _IdImage, string _file, bool _enabled)
    {
        IdImage = _IdImage;
        File = _file;
        Enabled = _enabled;
    }
}

public interface CreateImage
{
    [DataType(DataType.Upload)]
    public IFormFile File { get; set; }
}

public interface UpdateImage
{
    [DataType(DataType.Upload)]
    public IFormFile File { get; set; }
    public bool Enabled { get; set; }
}