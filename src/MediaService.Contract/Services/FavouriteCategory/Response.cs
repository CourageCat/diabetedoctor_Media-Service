using static MediaService.Contract.DTOs.FavouriteCategoryDTOs.FavouriteCategoryResponseDTO;

namespace MediaService.Contract.Services.FavouriteCategory;
public record FavouriteCategoryResponse(string Id, CategoryDTO Category, List<PostDTO> Posts);