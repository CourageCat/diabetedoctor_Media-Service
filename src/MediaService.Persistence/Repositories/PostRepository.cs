using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MongoDB.Bson;
using System.Data.Entity;

namespace MediaService.Persistence.Repositories;

public class PostRepository(MongoDbContext context) : RepositoryBase<Post>(context), IPostRepository
{
    private readonly MongoDbContext _context = context;
    public async Task<IEnumerable<BsonDocument>> FindListProjectedAsync(Expression<Func<Post, bool>> filter, string[] fieldsToProject, CancellationToken cancellationToken = default)
    {
        if (fieldsToProject == null || fieldsToProject.Length == 0)
            throw new ArgumentException("At least one field must be specified for projection.");

        var projection = Builders<Post>.Projection.Include(fieldsToProject[0]);

        for (int i = 1; i < fieldsToProject.Length; i++)
        {
            projection = projection.Include(fieldsToProject[i]);
        }
        return await _context.Database.GetCollection<Post>(typeof(Post).Name).Find(filter)
            .Project<BsonDocument>(projection)
            .ToListAsync(cancellationToken);
    }

}
