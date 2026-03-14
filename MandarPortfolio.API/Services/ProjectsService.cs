using MongoDB.Driver;
using MandarPortfolio.API.Models;

namespace MandarPortfolio.API.Services;

public class ProjectsService
{
    private readonly IMongoCollection<Project> _collection;

    public ProjectsService(MongoDbService mongoDbService)
    {
        _collection = mongoDbService.Projects;
    }

    public async Task<List<Project>> GetAllAsync() =>
        await _collection.Find(_ => true)
            .SortBy(p => p.DisplayOrder)
            .ToListAsync();

    public async Task<Project?> GetByIdAsync(string id) =>
        await _collection.Find(p => p.Id == id).FirstOrDefaultAsync();

    public async Task CreateAsync(Project project) =>
        await _collection.InsertOneAsync(project);

    public async Task CreateManyAsync(List<Project> projects) =>
        await _collection.InsertManyAsync(projects);

    public async Task UpdateAsync(string id, Project project) =>
        await _collection.ReplaceOneAsync(p => p.Id == id, project);

    public async Task DeleteAsync(string id) =>
        await _collection.DeleteOneAsync(p => p.Id == id);

    public async Task<long> CountAsync() =>
        await _collection.CountDocumentsAsync(_ => true);
}
