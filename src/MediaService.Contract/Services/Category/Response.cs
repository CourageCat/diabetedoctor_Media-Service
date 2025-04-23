using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Contract.Services.Category;

public record CategoryResponse(string Id, string Name, string Description, string ImageUrl, DateTime CreatedDate, bool IsAddedToFavourite);