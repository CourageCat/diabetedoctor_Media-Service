namespace MediaService.Contract.Infrastructure.Services;
public interface ISearchEngineService<TEntity>
{
    // Create Index
    Task CreateIndexIfNotExistsAsync(string indexName, CancellationToken cancellationToken);
    Task CreateVietnameseSettingIfNotExistsAsync(CancellationToken cancellationToken);

    // Check Index Existed
    Task<bool> CheckIndexExisted(string indexName, CancellationToken cancellationToken);

    // Add or update entity
    Task<bool> AddOrUpdate(TEntity entity, CancellationToken cancellationToken);
    // Add or update entity bulk
    Task<bool> AddOrUpdateBulk(IEnumerable<TEntity> entities, CancellationToken cancellationToken);

    // Get entity
    Task<TEntity?> Get(string key, CancellationToken cancellationToken);

    // Get all entities
    Task<List<TEntity>> Search(string? cursor, int pageSize, string sortType, Type type, bool isSortASC, Dictionary<string, string> shouldConditions, Dictionary<string, object> mustConditions, CancellationToken cancellationToken);
    // Count number of entities
    Task<long> Count(Dictionary<string, string> shouldConditions, Dictionary<string, object> mustConditions, CancellationToken cancellationToken);


    // Remove entity
    Task<bool> Remove(string key, CancellationToken cancellationToken);

    // Remove all entities
    Task<long?> RemoveAll(CancellationToken cancellationToken);
}
