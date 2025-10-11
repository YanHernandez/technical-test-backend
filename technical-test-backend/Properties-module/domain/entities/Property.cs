using Microsoft.AspNetCore.Http;
using Module.Images;

namespace Module.Properties;

public class Property
{
    public string IdProperty { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public decimal Price { get; set; }
    public string CodeInternal { get; set; }
    public string Description { get; set; }
    public int Year { get; set; }
    public decimal SqFt { get; set; }

    public Owner Owner { get; set; }
    public Image Image { get; set; }

    public Property(
        string _IdProperty,
        string _name,
        string _address,
        decimal _price,
        string _codeInternal,
        string _description,
        int _year,
        decimal _sqFt,
        Owner _Owner,
        Image _Image
    )
    {
        IdProperty = _IdProperty;
        Name = _name;
        Address = _address;
        Price = _price;
        CodeInternal = _codeInternal;
        Description = _description;
        Year = _year;
        SqFt = _sqFt;
        Owner = _Owner;
        Image = _Image;
    }
}

public class CreateProperty
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Year { get; set; }
    public decimal SqFt { get; set; }
    public CreateOwner Owner { get; set; } = null!;
    public IFormFile File { get; set; } = null!;
}

public class UpdateProperty
{
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = null!;
    public string Description { get; set; } = null!;
    public int Year { get; set; }
    public decimal SqFt { get; set; }
    public CreateOwner Owner { get; set; } = null!;
    public IFormFile File { get; set; } = null!;
}
