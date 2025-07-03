using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace MediaService.Contract.DTOs.PostDTOs;
public record UpdateDraftPostRequestDto
{
    public string Content { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    [FromBody]
    public List<string> Images { get; set; } = default!;
}
