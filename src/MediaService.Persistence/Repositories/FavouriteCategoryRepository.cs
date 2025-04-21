using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;

namespace MediaService.Persistence.Repositories;
public class FavouriteCategoryRepository(MongoDbContext context) : RepositoryBase<FavouriteCategory>(context), IFavouriteCategoryRepository
{
    private readonly MongoDbContext _context = context;
}
