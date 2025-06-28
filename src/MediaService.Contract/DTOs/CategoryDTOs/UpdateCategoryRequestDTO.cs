namespace MediaService.Contract.DTOs.CategoryDTOs;

public record UpdateCategoryRequestDto
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
}
