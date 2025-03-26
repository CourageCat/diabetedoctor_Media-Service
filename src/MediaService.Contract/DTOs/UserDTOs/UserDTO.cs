using MediaService.Contract.DTOs.MediaDTOs;

namespace MediaService.Contract.DTOs.UserDTOs;

public record UserDTO
    (Guid? Id,
    string Email = "",
    string FullName = "",
    string Gender = "",
    string IsActive = "",
    ImageDTO? Avatar = null);

