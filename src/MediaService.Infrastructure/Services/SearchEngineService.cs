using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Mapping;
using MediaService.Contract.Common;
using MediaService.Contract.Infrastructure.Services;
using MongoDB.Bson;
using System.Data.Entity.ModelConfiguration.Configuration;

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
    public async Task CreateIndexIfNotExistsAsync(string indexName, CancellationToken cancellationToken)
    {
        var existedIndex = await _client.Indices.ExistsAsync(indexName.ToLower(), cancellationToken);
        if (!existedIndex.Exists)
            await _client.Indices.CreateAsync(indexName.ToLower(), c => c
                .Mappings(m => m
                    .Dynamic(DynamicMapping.False)
                    .Properties(BuildPropertiesMappingFromType())),
                cancellationToken);
    }

    public async Task<bool> AddOrUpdate(TEntity entity, CancellationToken cancellationToken)
    {
        var response = await _client.IndexAsync(entity, idx => idx.Index(typeof(TEntity).Name.ToLower()).OpType(OpType.Index), cancellationToken);

        return response.IsValidResponse;
    }

    public async Task<bool> AddOrUpdateBulk(IEnumerable<TEntity> entities, string indexName, CancellationToken cancellationToken)
    {
        var response = await _client.BulkAsync(b => b.Index(typeof(TEntity).Name.ToLower()).UpdateMany(entities, (ud, u) => ud.Doc(u).DocAsUpsert(true)), cancellationToken);
        return response.IsValidResponse;
    }

    public async Task<TEntity?> Get(string key, CancellationToken cancellationToken)
    {
        var response = await _client.GetAsync<TEntity>(key, g => g.Index(typeof(TEntity).Name.ToLower()), cancellationToken);

        return response.IsValidResponse ? response.Source : default;
    }

    public async Task<List<TEntity>?> GetAll(int pageIndex, int pageSize, string sortType, bool isSortASC, CancellationToken cancellationToken)
    {
        var sortBy = sortType switch
        {
            "title" => $"{sortType}.keyword",
            _ => sortType
        };
        var sortOrder = isSortASC ? SortOrder.Asc : SortOrder.Desc;
        var response = await _client.SearchAsync<TEntity>(s => s
            //.Query(q => q.Fuzzy(fz => fz.Field(new Field("title")).Value("mì go").Fuzziness(new Fuzziness("AUTO"))))
            .Query(q => q.MatchPhrasePrefix(mpp => mpp
            .Field(new Field("title"))
            .Query("mì")))

            //        .Query(q => q
            //        .Bool(b => b
            //        .Should(
            //            sh => sh.Match(m => m
            //                .Field(new Field("title"))
            //                .Query("Mì goi")
            //                .Fuzziness(new Fuzziness("AUTO"))
            //        ),
            //        sh => sh.Prefix(p => p
            //            .Field(new Field("title"))
            //            .Value("Mì goi")
            //        )
            //    )
            //))
            .Sort(s => s.Field(new Field("title.keyword"), f => f.Order(sortOrder)))
            .From((pageIndex - 1) * pageSize)
            .Size(pageSize)
            .Indices(typeof(TEntity).Name.ToLower()
            ), cancellationToken);
        return response.IsValidResponse ? response.Documents.ToList() : default;
    }

    public async Task<bool> Remove(string key, CancellationToken cancellationToken)
    {
        var response = await _client.DeleteAsync<TEntity>(key, d => d.Index(typeof(TEntity).Name.ToLower()), cancellationToken);

        return response.IsValidResponse;
    }

    public async Task<long?> RemoveAll(CancellationToken cancellationToken)
    {
        var response = await _client.DeleteByQueryAsync<TEntity>(d => d.Indices(typeof(TEntity).Name.ToLower()), cancellationToken);

        return response.IsValidResponse ? response.Deleted : default;
    }

    private Properties BuildPropertiesMappingFromType()
    {
        var props = new Properties();
        var properties = typeof(TEntity).GetProperties();

        foreach (var prop in properties)
        {
            var propName = ToCamelCase(prop.Name);
            var propType = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

            if (propType == typeof(string))
            {
                props.Add(propName, new TextProperty
                {
                    Analyzer = "vi_analyzer",
                    Fields = new Properties
                {
                    { "keyword", new KeywordProperty() }
                }
                });
            }
            else if (propType == typeof(int))
            {
                props.Add(propName, new IntegerNumberProperty());
            }
            else if (propType == typeof(long))
            {
                props.Add(propName, new LongNumberProperty());
            }
            else if (propType == typeof(float))
            {
                props.Add(propName, new FloatNumberProperty());
            }
            else if (propType == typeof(double))
            {
                props.Add(propName, new DoubleNumberProperty());
            }
            else if (propType == typeof(decimal))
            {
                props.Add(propName, new DoubleNumberProperty());
            }
            else if (propType == typeof(bool))
            {
                props.Add(propName, new BooleanProperty());
            }
            else if (propType == typeof(DateTime))
            {
                props.Add(propName, new DateProperty());
            }
            else
            {
                // Object hoặc complex type: đánh index dưới dạng object và thêm keyword
                props.Add(propName, new ObjectProperty
                {
                    Enabled = true,
                    Fields = new Properties
                {
                    { "keyword", new KeywordProperty() }
                }
                });
            }
        }

        return props;
    }

    private string ToCamelCase(string name)
    {
        if (string.IsNullOrEmpty(name) || char.IsLower(name[0]))
            return name;

        return char.ToLowerInvariant(name[0]) + name.Substring(1);
    }


}
