using MongoDB.Driver;
using MandarPortfolio.API.Models;

namespace MandarPortfolio.API.Services;

public class SkillsService
{
    private readonly IMongoCollection<Skill> _collection;

    public SkillsService(MongoDbService mongoDbService)
    {
        _collection = mongoDbService.Skills;
    }

    public async Task<List<Skill>> GetAllAsync() =>
        await _collection.Find(_ => true)
            .SortBy(s => s.DisplayOrder)
            .ToListAsync();

    public async Task<Skill?> GetByIdAsync(string id) =>
        await _collection.Find(s => s.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Skill skill) =>
        await _collection.InsertOneAsync(skill);

    public async Task CreateManyAsync(List<Skill> skills) =>
        await _collection.InsertManyAsync(skills);

    public async Task UpdateAsync(string id, Skill skill) =>
        await _collection.ReplaceOneAsync(s => s.Id == id, skill);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(s => s.Id == id);

    public async Task<long> CountAsync() =>
        await _collection.CountDocumentsAsync(_ => true);
}
