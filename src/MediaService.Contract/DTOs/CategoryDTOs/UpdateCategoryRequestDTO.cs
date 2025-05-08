namespace MediaService.Contract.DTOs.CategoryDTOs;

public record UpdateCategoryRequestDTO
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public IFormFile? Image { get; set; }
}
