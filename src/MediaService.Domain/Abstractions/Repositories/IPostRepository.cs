using MediaService.Domain.Models;
using MongoDB.Bson;
using System.Linq.Expressions;
namespace MediaService.Domain.Abstractions.Repositories;
public interface IPostRepository : IRepositoryBase<Post>
{
    Task<IEnumerable<BsonDocument>> FindListProjectedAsync(Expression<Func<Post, bool>> filter, string[] fieldsToProject, CancellationToken cancellationToken = default);
}
