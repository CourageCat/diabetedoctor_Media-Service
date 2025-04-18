using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;

namespace MediaService.Persistence.Repositories;

public class CategoryRepository(MongoDbContext context) : RepositoryBase<Category>(context), ICategoryRepository
{
    private readonly MongoDbContext _context = context;
}
