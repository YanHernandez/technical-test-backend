using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

public class CreatePropertyTraceDto
{
    [DefaultValue("2025-10-09")]
    public DateTime DateSale { get; set; }

    [DefaultValue("Armando Hernandez")]
    public string Name { get; set; } = null!;

    [DefaultValue(250000000)]
    public decimal Value { get; set; }

    [DefaultValue(2500)]
    public decimal Tax { get; set; }

    [DefaultValue("XDF123")]
    public string IdProperty { get; set; } = null!;
}

public class UpdatePropertyTraceDto
{
    [DefaultValue("2025-10-09")]
    public DateTime DateSale { get; set; }

    [DefaultValue("Armando Hernandez")]
    public string Name { get; set; } = null!;

    [DefaultValue(250000000)]
    public decimal Value { get; set; }

    [DefaultValue(250000000)]
    public decimal Tax { get; set; }

    [DefaultValue("XDF123")]
    public string IdProperty { get; set; } = null!;
}

public class PropertyTraceDto
{
    public string IdPropertyTrace { get; set; } = null!;
    public DateTime DateSale { get; set; }
    public string Name { get; set; } = null!;
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public string IdProperty { get; set; } = null!;
}
