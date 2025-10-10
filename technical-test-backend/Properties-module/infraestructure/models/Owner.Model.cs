using Module.Images;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Module.Properties;

[BsonIgnoreExtraElements]
public class OwnerModel
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdOwner { get; set; } = null!;

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, ErrorMessage = "Name cannot be longer than 100 characters")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(200, ErrorMessage = "Address cannot be longer than 200 characters")]
    public string Address { get; set; } = null!;

    [BsonRepresentation(BsonType.ObjectId)]
    [Required(ErrorMessage = "Owner ID is required")]
    public string ImageId { get; set; } = null!;

    [BsonElement("image")]
    public ImageModel Photo { get; set; } = null!;
    

    [Required(ErrorMessage = "Birthday is required")]
    [DataType(DataType.Date)]
    public DateTime Birthday { get; set; }

}