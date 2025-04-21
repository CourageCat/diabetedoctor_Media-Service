using MongoDB.Bson;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace MediaService.Domain.Abstractions.Repositories;

public interface IRepositoryBase<TEntity>
{
    Task<long> CountAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default);
    Task<TEntity> FindSingleAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default);
    Task<TEntity> FindByIdAsync(string id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TEntity>> FindListAsync(Expression<Func<TEntity, bool>> filter, CancellationToken cancellationToken = default);
    Task CreateAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task CreateManyAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    Task UpdateAsync(string id, TEntity entity, CancellationToken cancellationToken = default);
    Task UpdateAsync(ObjectId id, TEntity entity, CancellationToken cancellationToken = default);
    Task DeleteAsync(string id, CancellationToken cancellationToken = default);
    Task DeleteAsync(ObjectId id, CancellationToken cancellationToken = default);
    Task DeleteManyAsync(IEnumerable<ObjectId> ids, CancellationToken cancellationToken = default);
    Task DeleteAllAsync(CancellationToken cancellationToken = default);
}