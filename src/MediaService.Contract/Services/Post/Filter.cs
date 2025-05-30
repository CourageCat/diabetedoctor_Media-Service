using MediaService.Contract.Enumarations.Post;

namespace MediaService.Contract.Services.Post;
public static class Filter
{
    public record PostFilter(string? SearchContent, string? CategoryId, string? UserCreatedId, string? UserBookMarkedId);
}
