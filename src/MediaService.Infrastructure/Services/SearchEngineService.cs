using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Mapping;
using Elastic.Clients.Elasticsearch.QueryDsl;
using System.Text;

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
                .Settings(s => s
                    .Analysis(a => a
                    .TokenFilters(tf => tf
                        .AsciiFolding("no_diacritics", af => af.PreserveOriginal(false))
                    )
                    .Analyzers(an => an
                        .Custom("vi_no_diacritics", ca => ca
                            .Tokenizer("standard")
                            .Filter(new List<string> { "lowercase", "no_diacritics" })
                ))))
                .Mappings(m => m
                    .Dynamic(DynamicMapping.False)
                    .Properties(BuildPropertiesMappingFromType())),
                cancellationToken);
    }

    public async Task CreateVietnameseSettingIfNotExistsAsync(CancellationToken cancellationToken)
    {
        const string templateName = "shared_template";

        var existsResponse = await _client.Indices.ExistsIndexTemplateAsync(templateName, cancellationToken);
        if (existsResponse.Exists)
        {
            return;
        }
        var dictionaryMapping = new Dictionary<string, DynamicTemplate>();
        var dynamicTemplate = DynamicTemplate.Mapping(new TextProperty
        {
            Analyzer = "my_analyzer",
            Fields = new Properties
            {
                {
                    "keyword", new KeywordProperty
                    {
                        IgnoreAbove = 256
                    }
                }
             }
        });
        dynamicTemplate.MatchMappingType = new List<string> { "string" };
        dictionaryMapping.Add("strings_with_keyword", dynamicTemplate);

        var putTemplateResponse = await _client.Indices.PutTemplateAsync(templateName, t => t
            .IndexPatterns(new List<string> { "*_index" })
            .Settings(s => s
                .Analysis(a => a
                    .Analyzers(an => an
                        .Custom("my_analyzer", ca => ca
                            .Tokenizer("vi_tokenizer")
                            .Filter(new List<string> { "lowercase", "asciifolding" })
                        )
                    )
                )
            )
            .Mappings(m => m
                .DynamicTemplates(new List<IDictionary<string, DynamicTemplate>> { dictionaryMapping })
            )
        );
    }

    public async Task<bool> AddOrUpdate(TEntity entity, CancellationToken cancellationToken)
    {
        var response = await _client.IndexAsync(entity, idx => idx.Index($"{typeof(TEntity).Name.ToLower()}_index").OpType(OpType.Index), cancellationToken);

        return response.IsValidResponse;
    }

    public async Task<bool> AddOrUpdateBulk(IEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        var response = await _client.BulkAsync(b => b.Index($"{typeof(TEntity).Name.ToLower()}_index").UpdateMany(entities, (ud, u) => ud.Doc(u).DocAsUpsert(true)), cancellationToken);
        return response.IsValidResponse;
    }

    public async Task<TEntity?> Get(string key, CancellationToken cancellationToken)
    {
        var response = await _client.GetAsync<TEntity>(key, g => g.Index($"{typeof(TEntity).Name.ToLower()}_index"), cancellationToken);

        return response.IsValidResponse ? response.Source : default;
    }

    public async Task<List<TEntity>> Search(string? cursor, int pageSize, string sortType, Type type, bool isSortASC, Dictionary<string, string> shouldConditions, Dictionary<string, object> mustConditions, CancellationToken cancellationToken)
    {
        var sortTypeValue = type.Name switch
        {
            "String" => $"{sortType}.keyword",
            _ => sortType
        };
        var test = DateTime.Now.ToString("o");
        List<FieldValue>? searchAfter = null;
        if (!string.IsNullOrEmpty(cursor))
        {
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(cursor));
            var parts = decoded.Split('|');
            searchAfter = [parts[0], parts[1]];
        }

        var sortOrder = new FieldSort();
        sortOrder.Order = isSortASC ? SortOrder.Asc : SortOrder.Desc;
        var response = await _client.SearchAsync<TEntity>(s => s
            .Query(q => q
                .Bool(new BoolQuery
                    {
                        Must = BuildMustQueries(mustConditions),
                        Should = BuildShouldQueries(shouldConditions),
                        MinimumShouldMatch = (BuildMustQueries(mustConditions) != null && BuildShouldQueries(shouldConditions) != null) ? 1 : null
                    }
                )
            )
            .Sort([
                SortOptions.Field(new Field(sortTypeValue), sortOrder),
                SortOptions.Field(new Field("id.keyword"), sortOrder),
            ])
            .SearchAfter(searchAfter)
            .Size(pageSize + 1)
            .Indices($"{typeof(TEntity).Name.ToLower()}_index"), cancellationToken);
        return response.IsValidResponse ? response.Documents.ToList() : new List<TEntity>();
    }

    public async Task<long> Count(Dictionary<string, string> shouldConditions, Dictionary<string, object> mustConditions, CancellationToken cancellationToken)
    {
        var response = await _client.CountAsync<TEntity>(s => s
            .Query(q => q
                .Bool(new BoolQuery
                    {
                        Must = BuildMustQueries(mustConditions),
                        Should = BuildShouldQueries(shouldConditions),
                        MinimumShouldMatch = (BuildMustQueries(mustConditions) != null && BuildShouldQueries(shouldConditions) != null) ? 1 : null
                    }
                )
            )
            .Indices($"{typeof(TEntity).Name.ToLower()}_index"), cancellationToken);
        return response.IsValidResponse ? response.Count : 0;
    }

    public async Task<bool> Remove(string key, CancellationToken cancellationToken)
    {
        var response = await _client.DeleteAsync<TEntity>(key, d => d.Index($"{typeof(TEntity).Name.ToLower()}_index"), cancellationToken);

        return response.IsValidResponse;
    }

    public async Task<long?> RemoveAll(CancellationToken cancellationToken)
    {
        var response = await _client.DeleteByQueryAsync<TEntity>(d => d.Indices($"{typeof(TEntity).Name.ToLower()}_index"), cancellationToken);

        return response.IsValidResponse ? response.Deleted : default;
    }

    public async Task<bool> CheckIndexExisted(string indexName, CancellationToken cancellationToken)
    {
        var response = await _client.Indices.ExistsAsync<TEntity>(indexName, cancellationToken);
        return response.IsValidResponse ? response.Exists : false;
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
                        { "keyword", new KeywordProperty() },
                        { "no_diacritics", new TextProperty { Analyzer = "vi_no_diacritics" } }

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

    private List<Query>? BuildShouldQueries(Dictionary<string, string> conditions)
    {
        var queries = new List<Query>();

        if (conditions.Count == 0) return null;

        foreach (var kvp in conditions)
        {
            var field = kvp.Key;
            var value = kvp.Value;
            queries.Add(new MatchQuery(new Field(field))
            {
                Query = value,
                Fuzziness = new Fuzziness("AUTO")
            });

            queries.Add(new PrefixQuery(new Field(field))
            {
                Value = value
            });
        }
        return queries;
    }

    private List<Query>? BuildMustQueries(Dictionary<string, object> conditions)
    {
        var queries = new List<Query>();

        if (conditions.Count == 0) return null;

        foreach (var kvp in conditions)
        {
            var field = kvp.Key;
            var value = kvp.Value;
            switch (value)
            {
                case string s:
                    queries.Add(new TermQuery(new Field($"{field}.keyword")) { Value = s });
                    break;
                case int i:
                    queries.Add(new TermQuery(new Field(field)) { Value = i });
                    break;
                case long l:
                    queries.Add(new TermQuery(new Field(field)) { Value = l });
                    break;
                case double d:
                    queries.Add(new TermQuery(new Field(field)) { Value = d });
                    break;
                case float f:
                    queries.Add(new TermQuery(new Field(field)) { Value = f });
                    break;
                case bool b:
                    queries.Add(new TermQuery(new Field(field)) { Value = b });
                    break;
                default:
                    throw new InvalidOperationException($"Unsupported data type: {value?.GetType()}");
            }
        }
        return queries;
    }
}
