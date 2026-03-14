using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MandarPortfolio.API.Models;

public class Education
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int SrNo { get; set; }
    public string Degree { get; set; } = string.Empty;
    public string University { get; set; } = string.Empty;
    public string InstituteName { get; set; } = string.Empty;
    public string Score { get; set; } = string.Empty;
    public string Year { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
