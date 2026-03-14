using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MandarPortfolio.API.Models;

public class Project
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string RealTimeUse { get; set; } = string.Empty;
    public List<string> Technologies { get; set; } = new();
    public List<string> KeyFeatures { get; set; } = new();
    public string Internship { get; set; } = string.Empty;
    public string InternshipPeriod { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
