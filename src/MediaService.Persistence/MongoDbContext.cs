namespace MediaService.Persistence;

public class MongoDbContext
{
    public MongoDbContext(IOptions<MongoDbSetting> mongoDbSetting)
    {
        Client = new MongoClient(mongoDbSetting.Value.ConnectionString);
        Database = Client.GetDatabase(mongoDbSetting.Value.DatabaseName);
    }

    public IMongoDatabase Database { get; }
    public IMongoClient Client { get; }

}