namespace MediaService.Contract.Services.Category;

public record CreateCategoryCommand(string Name, string Description, IFormFile Image) : ICommand;
public record DeleteCategoryCommand(string Id) : ICommand;
public record UpdateCategoryCommand(string Id, string? Name, string? Description, IFormFile? Image) : ICommand;
