namespace MediaService.Contract.Services.FavouriteCategory;

public record UpdateFavouriteCategoryCommand(List<string> CategoryIds, string UserId) : ICommand;
