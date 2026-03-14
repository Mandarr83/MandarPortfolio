using MongoDB.Driver;
using MandarPortfolio.API.Models;

namespace MandarPortfolio.API.Services;

public class EducationService
{
    private readonly IMongoCollection<Education> _collection;

    public EducationService(MongoDbService mongoDbService)
    {
        _collection = mongoDbService.Education;
    }

    public async Task<List<Education>> GetAllAsync() =>
        await _collection.Find(_ => true)
            .SortBy(e => e.DisplayOrder)
            .ToListAsync();

    public async Task<Education?> GetByIdAsync(string id) =>
        await _collection.Find(e => e.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Education education) =>
        await _collection.InsertOneAsync(education);

    public async Task CreateManyAsync(List<Education> educations) =>
        await _collection.InsertManyAsync(educations);

    public async Task UpdateAsync(string id, Education education) =>
        await _collection.ReplaceOneAsync(e => e.Id == id, education);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(e => e.Id == id);

    public async Task<long> CountAsync() =>
        await _collection.CountDocumentsAsync(_ => true);
}
