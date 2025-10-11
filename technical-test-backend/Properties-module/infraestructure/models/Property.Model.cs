using System.ComponentModel.DataAnnotations;
using Module.Images;
using Module.PropertiesTrace;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Module.Properties;

[BsonIgnoreExtraElements]
public class PropertyModel
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdProperty { get; set; } = null!;

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters")]
    public string Address { get; set; } = null!;

    [Required(ErrorMessage = "Price is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Internal code is required")]
    [StringLength(50, ErrorMessage = "Internal code cannot be longer than 50 characters")]
    public string CodeInternal { get; set; } = null!;

    [Required(ErrorMessage = "Year is required")]
    [Range(1800, 9999, ErrorMessage = "Year must be between 1800 and 9999")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Description is required")]
    [StringLength(500, ErrorMessage = "Description cannot be longer than 500 characters")]
    public string Description { get; set; } = null!;

    [Required(ErrorMessage = "Square feet is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Square feet must be greater than or equal to 0")]
    public decimal SqFt { get; set; }

    // Owner relationship
    [BsonRepresentation(BsonType.ObjectId)]
    [Required(ErrorMessage = "Owner ID is required")]
    public string OwnerId { get; set; } = null!;

    [BsonElement("owner")]
    public OwnerModel Owner { get; set; } = null!;

    // Owner relationship
    [BsonRepresentation(BsonType.ObjectId)]
    [Required(ErrorMessage = "Owner ID is required")]
    public string ImageId { get; set; } = null!;

    [BsonElement("image")]
    public ImageModel Image { get; set; } = null!;

    // Collection of property traces
    [BsonIgnore]
    public List<PropertyTraceModel> PropertyTraces { get; set; } = new List<PropertyTraceModel>();
}
