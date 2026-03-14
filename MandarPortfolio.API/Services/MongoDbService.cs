using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MandarPortfolio.API.Models;

namespace MandarPortfolio.API.Services;

public class MongoDbService
{
    private readonly IMongoDatabase _database;

    public MongoDbService(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
    }

    public IMongoCollection<Education> Education =>
        _database.GetCollection<Education>("education");

    public IMongoCollection<Skill> Skills =>
        _database.GetCollection<Skill>("skills");

    public IMongoCollection<Project> Projects =>
        _database.GetCollection<Project>("projects");
}
