using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MandarPortfolio.API.Models;

public class Skill
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Category { get; set; } = string.Empty;
    public List<SkillItem> Items { get; set; } = new();
    public string Icon { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

public class SkillItem
{
    public string Name { get; set; } = string.Empty;
    public int Proficiency { get; set; } // 1-100
}
