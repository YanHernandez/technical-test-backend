
using Module.Properties;
namespace Module.PropertiesTrace;

public class PropertyTrace
{
    public string IdPropertyTrace { get; set; }
    public DateTime DateSale { get; set; }
    public string Name { get; set; }
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public Property Property { get; set; } = null!;

    public PropertyTrace(string _IdPropertyTrace, DateTime _dateSale, string _name, decimal _value, decimal _tax)
    {
        IdPropertyTrace = _IdPropertyTrace;
        DateSale = _dateSale;
        Name = _name;
        Value = _value;
        Tax = _tax;
    }
}

public class CreatePropertyTrace
{
    public string Name { get; set; } = null!;
    public DateTime DateSale { get; set; }
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public string IdProperty { get; set; } = null!;
}

public class UpdatePropertyTrace
{
    public string Name { get; set; } = null!;
    public DateTime DateSale { get; set; }
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
    public string IdProperty { get; set; } = null!;
}
