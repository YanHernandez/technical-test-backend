using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;
using Module.Properties;

namespace Module.PropertiesTrace;

public class PropertyTraceModel
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? IdPropertyTrace { get; set; }

    [Required(ErrorMessage = "Date of sale is required")]
    [DataType(DataType.Date)]
    public DateTime DateSale { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Value is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Value must be greater than or equal to 0")]
    public decimal Value { get; set; }

    [Required(ErrorMessage = "Tax is required")]
    [Range(0, 100, ErrorMessage = "Tax must be between 0 and 100")]
    public decimal Tax { get; set; }

    // Reference to the parent property
    [BsonRepresentation(BsonType.ObjectId)]
    [Required(ErrorMessage = "Property ID is required")]
    public string PropertyId { get; set; } = null!;

    [BsonIgnore]
    public PropertyModel? Property { get; set; }
}