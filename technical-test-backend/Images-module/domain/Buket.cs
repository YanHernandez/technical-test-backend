using System.ComponentModel.DataAnnotations;

namespace Module.Images;

public class Buket
{
    public string IdImage { get; set; }
    public string File { get; set; }
    public bool Enabled { get; set; }

    public Buket(string _IdImage, string _file, bool _enabled)
    {
        IdImage = _IdImage;
        File = _file;
        Enabled = _enabled;
    }
}