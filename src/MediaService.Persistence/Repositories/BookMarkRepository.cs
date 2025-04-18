using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;

namespace MediaService.Persistence.Repositories;
public class BookMarkRepository(MongoDbContext context)
    : RepositoryBase<BookMark>(context), IBookMarkRepository
{
    private readonly MongoDbContext _context = context;
}
