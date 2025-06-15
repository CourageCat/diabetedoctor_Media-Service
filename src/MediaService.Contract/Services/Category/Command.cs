using MongoDB.Bson;

namespace MediaService.Contract.Services.Category;

public record CreateCategoryCommand(string Name, string Description, IFormFile Image) : ICommand;
public record DeleteCategoryCommand(ObjectId Id) : ICommand;
public record UpdateCategoryCommand(ObjectId Id, string? Name, string? Description, IFormFile? Image) : ICommand;
