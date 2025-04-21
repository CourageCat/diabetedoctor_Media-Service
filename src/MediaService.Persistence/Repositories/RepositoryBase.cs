using MediaService.Domain.Abstractions.Repositories;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using SharpCompress.Common;

namespace MediaService.Persistence.Repositories;

public class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : class
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<TEntity> DbSet;

    public RepositoryBase(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<TEntity>(typeof(TEntity).Name);
    }

    public async Task<long> CountAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default)
    {
        return await DbSet.CountDocumentsAsync(filter, null, cancellationToken);
    }

    public async Task<TEntity> FindSingleAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default)
    {
        return await DbSet.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<TEntity> FindByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await DbSet.Find(Builders<TEntity>.Filter.Eq("_id", id)).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IEnumerable<TEntity>> FindListAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default)
    {
        return await DbSet.Find(filter).ToListAsync(cancellationToken);
    }
    
    public async Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSet.InsertOneAsync(entity, null, cancellationToken);
    }

    public async Task CreateManyAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        await DbSet.InsertManyAsync(entities, null, cancellationToken);
    }

    public async Task UpdateAsync(string id, TEntity entity, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq("_id", id);
        ReplaceOptions updateOptions = null;
        await DbSet.ReplaceOneAsync(filter, entity, updateOptions, cancellationToken);
    }

    public async Task UpdateAsync(ObjectId id, TEntity entity, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq("_id", id);
        ReplaceOptions updateOptions = null;
        await DbSet.ReplaceOneAsync(filter, entity, updateOptions, cancellationToken);
    }

    public async Task DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq("_id", id);
        await DbSet.DeleteOneAsync(filter, cancellationToken);
    }
    public async Task DeleteManyAsync(IEnumerable<ObjectId> ids, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.In("_id", ids);
        await DbSet.DeleteManyAsync(filter, cancellationToken);
    }

    public async Task DeleteAsync(ObjectId id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Eq("_id", id);
        await DbSet.DeleteOneAsync(filter, cancellationToken);
    }
    public async Task DeleteAllAsync(CancellationToken cancellationToken = default)
    {
        var filter = Builders<TEntity>.Filter.Empty;
        await DbSet.DeleteManyAsync(filter, cancellationToken);
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}