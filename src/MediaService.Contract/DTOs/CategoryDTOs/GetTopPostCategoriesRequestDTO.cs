using MediaService.Contract.Enumarations.Post;

namespace MediaService.Contract.DTOs.CategoryDTOs;
public record GetTopPostCategoriesRequestDTO
{
    public int NumberOfCategories { get; set; }
}
