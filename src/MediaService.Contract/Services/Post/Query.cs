using MediaService.Contract.Enumarations.Post;
using static MediaService.Contract.Services.Post.Filter;

namespace MediaService.Contract.Services.Post;
public record GetAllPostsQuery(int PageIndex, int PageSize, PostFilter FilterParams, string SortType, bool IsSortASC, string[] SelectedColumns) : IQuery<Success<PagedResult<PostResponse>>>;
public record GetAllPostsByUserQuery(int PageIndex, int PageSize, PostFilter FilterParams, string SortType, bool IsSortASC, string[] SelectedColumns) : IQuery<Success<PagedResult<PostResponse>>>;

public record GetPostByIdQuery(string Id) : IQuery<Success<PostResponse>>;
public record GetPostByIdByUserQuery(string Id, string UserId) : IQuery<Success<PostResponse>>;

public record GetTopViewPostsQuery(int NumberOfPosts, int NumberOfDays) : IQuery<Success<IEnumerable<PostResponse>>>;
public record GetTopViewPostsByUserQuery(string UserId, int NumberOfPosts, int NumberOfDays) : IQuery<Success<IEnumerable<PostResponse>>>;


