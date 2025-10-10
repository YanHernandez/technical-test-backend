using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace Module.Images;

[BsonIgnoreExtraElements]
public class ImageModel
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string IdImage { get; set; } = null!;

    [Required(ErrorMessage = "File URL is required")]
    public string File { get; set; } = null!;

    public bool Enabled { get; set; }
}
