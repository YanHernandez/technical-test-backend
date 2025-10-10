using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Module.Images;

namespace Module.Properties;

public class Owner
{

    public string IdOwner { get; }
    public string Name { get; }
    public string Address { get; }

    public Image Photo { get; }
    public DateTime Birthday { get; }

    public Owner(string _IdOwner, string _name, string _address, Image _Image, DateTime _birthday)
    {
        IdOwner = _IdOwner;
        Name = _name;
        Address = _address;
        Photo = _Image;
        Birthday = _birthday;
    }
}

public class CreateOwner
{
    public string Name { get; set; } = null!;

    public string Address { get; set; } = null!;

    [DataType(DataType.Upload)]
    public IFormFile Photo { get; set; } = null!;

    public DateTime Birthday { get; set; }
}