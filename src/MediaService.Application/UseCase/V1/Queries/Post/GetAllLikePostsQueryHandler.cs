using MediaService.Contract.Services.Post;

namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetAllLikePostsQueryHandler(IMongoDbContext context) : IQueryHandler<GetAllLikePostsQuery, Success<IEnumerable<PostResponse>>>
{
    public Task<Result<Success<IEnumerable<PostResponse>>>> Handle(GetAllLikePostsQuery request, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
