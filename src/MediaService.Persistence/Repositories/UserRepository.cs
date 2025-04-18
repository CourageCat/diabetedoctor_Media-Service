using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;

namespace MediaService.Persistence.Repositories;

public class UserRepository(MongoDbContext context) : RepositoryBase<User>(context), IUserRepository
{
    private readonly MongoDbContext _context = context;
}
