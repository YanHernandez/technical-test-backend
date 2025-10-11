using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

public class CreatePropertyDto
{
    [DefaultValue("Casa en las cabañas")]
    public string Name { get; set; } = null!;

    [DefaultValue("Cra 8 # 98 - 45")]
    public string Address { get; set; } = null!;

    [DefaultValue(250000000)]
    public decimal Price { get; set; }

    [DefaultValue("XDF123")]
    public string CodeInternal { get; set; } = null!;

    [DefaultValue(2020)]
    public int Year { get; set; }

    [DefaultValue("Casa en las cabañas")]
    public string Description { get; set; } = null!;

    [DefaultValue(250000000)]
    public decimal SqFt { get; set; }
    public CreateOwnerDto Owner { get; set; } = null!;

    [DataType(DataType.Upload)]
    public IFormFile File { get; set; } = null!;
}

public class UpdatePropertyDto
{
    [DefaultValue("Casa en las cabañas")]
    public string Name { get; set; } = null!;

    [DefaultValue("Cra 8 # 98 - 45")]
    public string Address { get; set; } = null!;

    [DefaultValue(250000000)]
    public decimal Price { get; set; }

    [DefaultValue("XDF123")]
    public string CodeInternal { get; set; } = null!;

    [DefaultValue("Casa en las cabañas")]
    public string Description { get; set; } = null!;

    [DefaultValue(250000000)]
    public decimal SqFt { get; set; }

    [DefaultValue(2020)]
    public int Year { get; set; }

    [DataType(DataType.Upload)]
    public IFormFile File { get; set; } = null!;
}

public class PropertyDto
{
    public string IdProperty { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Address { get; set; } = null!;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = null!;
    public int Year { get; set; }
    public string Description { get; set; } = null!;
    public decimal SqFt { get; set; }
    public string ImageUrl { get; set; } = null!;
}
