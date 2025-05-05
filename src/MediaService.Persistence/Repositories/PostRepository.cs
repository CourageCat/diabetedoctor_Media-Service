using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MongoDB.Bson;
using System.Data.Entity;

namespace MediaService.Persistence.Repositories;

public class PostRepository(MongoDbContext context) : RepositoryBase<Post>(context), IPostRepository
{
}
