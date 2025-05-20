namespace MediaService.Contract.Infrastructure.Services;
public interface ISearchEngineService<TEntity>
{
    // Create Index
    Task CreateIndexIfNotExistsAsync(string indexName, CancellationToken cancellationToken);

    // Add or update entity
    Task<bool> AddOrUpdate(TEntity entity, CancellationToken cancellationToken);
    // Add or update entity bulk
    Task<bool> AddOrUpdateBulk(IEnumerable<TEntity> entities, string indexName, CancellationToken cancellationToken);

    // Get entity
    Task<TEntity?> Get(string key, CancellationToken cancellationToken);

    // Get all entities
    Task<List<TEntity>?> GetAll(int pageIndex, int pageSize, string sortType, bool isSortASC, CancellationToken cancellationToken);

    // Remove entity
    Task<bool> Remove(string key, CancellationToken cancellationToken);

    // Remove all entities
    Task<long?> RemoveAll(CancellationToken cancellationToken);
}
