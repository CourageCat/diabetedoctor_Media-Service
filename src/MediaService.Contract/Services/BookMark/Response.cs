using static MediaService.Contract.DTOs.PostDTOs.BookMarkResponseDTO;

namespace MediaService.Contract.Services.BookMark;
public record BookMarkResponse(string Id, DateTime CreatedDate, PostResponseDTO Post);