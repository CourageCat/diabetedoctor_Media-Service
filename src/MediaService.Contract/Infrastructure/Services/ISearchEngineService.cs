namespace MediaService.Contract.Infrastructure.Services;
public interface ISearchEngineService<TEntity>
{
    // Create Index
    Task CreateIndexIfNotExistsAsync(string indexName);

    // Add or update entity
    Task<bool> AddOrUpdate(TEntity entity);
    // Add or update entity bulk
    Task<bool> AddOrUpdateBulk(IEnumerable<TEntity> entities, string indexName);

    // Get entity
    Task<TEntity?> Get(string key);

    // Get all entities
    Task<List<TEntity>?> GetAll();

    // Remove entity
    Task<bool> Remove(string key);

    // Remove all entities
    Task<long?> RemoveAll();
}
