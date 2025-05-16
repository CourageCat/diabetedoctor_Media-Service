using Elastic.Clients.Elasticsearch;
using MediaService.Contract.Infrastructure.Services;
using MongoDB.Bson;

namespace MediaService.Infrastructure.Services;

public class SearchEngineService<TEntity> : ISearchEngineService<TEntity> where TEntity : class
{
    private readonly ElasticsearchClient _client;
    private readonly ElasticSearchSetting _elasticSettings;
    public SearchEngineService(IOptions<ElasticSearchSetting> options)
    {
        _elasticSettings = options.Value;

        var settings = new ElasticsearchClientSettings(new Uri(_elasticSettings.Url))
            //.Authentication()
            .DefaultIndex(_elasticSettings.DefaultIndex);

        _client = new ElasticsearchClient(settings);
    }
    public async Task CreateIndexIfNotExistsAsync(string indexName)
    {
        var existedIndex = await _client.Indices.ExistsAsync(indexName);
        if (existedIndex.Exists)
            await _client.Indices.CreateAsync(indexName);
    }

    public async Task<bool> AddOrUpdate(TEntity entity)
    {
        var response = await _client.IndexAsync(entity, idx => idx.Index(typeof(TEntity).Name.ToLower()).OpType(OpType.Index));

        return response.IsValidResponse;
    }

    public async Task<bool> AddOrUpdateBulk(IEnumerable<TEntity> entities, string indexName)
    {
        var response = await _client.BulkAsync(b => b.Index(typeof(TEntity).Name.ToLower()).UpdateMany(entities, (ud, u) => ud.Doc(u).DocAsUpsert(true)));
        return response.IsValidResponse;
    }

    public async Task<TEntity?> Get(string key)
    {
        var response = await _client.GetAsync<TEntity>(key, g => g.Index(typeof(TEntity).Name.ToLower()));

        return response.IsValidResponse ? response.Source : default;
    }

    public async Task<List<TEntity>?> GetAll()
    {
        var response = await _client.SearchAsync<TEntity>(s => s.Indices(typeof(TEntity).Name.ToLower()));

        return response.IsValidResponse ? response.Documents.ToList() : default;
    }

    public async Task<bool> Remove(string key)
    {
        var response = await _client.DeleteAsync<TEntity>(key, d =>  d.Index(typeof(TEntity).Name.ToLower()));

        return response.IsValidResponse;
    }

    public async Task<long?> RemoveAll()
    {
        var response = await _client.DeleteByQueryAsync<TEntity>(d => d.Indices(typeof(TEntity).Name.ToLower()));

        return response.IsValidResponse ? response.Deleted : default;
    }
}
