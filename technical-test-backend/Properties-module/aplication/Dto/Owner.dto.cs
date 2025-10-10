using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

public class CreateOwnerDto
{
    [DefaultValue("John Doe")]
    public string Name { get; set; } = null!;

    [DefaultValue("123 Main St, Anytown, USA")]
    public string Address { get; set; } = null!;

    [DataType(DataType.Upload)]
    public IFormFile Photo { get; set; } = null!;

    [DefaultValue("1990-01-01")]
    public DateTime Birthday { get; set; }
}

public class OwnerDto
{
    [DefaultValue("John Doe")]
    public string Name { get; set; } = null!;

    [DefaultValue("123 Main St, Anytown, USA")]
    public string Address { get; set; } = null!;

    [DataType(DataType.Upload)]
    public IFormFile Photo { get; set; } = null!;

    [DefaultValue("1990-01-01")]
    public DateTime Birthday { get; set; }
}
