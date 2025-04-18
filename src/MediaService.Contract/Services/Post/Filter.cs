using MediaService.Contract.Enumarations.Post;

namespace MediaService.Contract.Services.Post;
public static class Filter
{
    public record PostFilter(string? Title, string? Content, string? CategoryId, string? UserCreatedId, string? UserBookMarkedId);
}
