namespace MediaService.Contract.DTOs.PostDTOs;
public static class PostResponseDTO
{
    public class CategoryDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string PublicUrl { get; set; }
    }

    public class UserDTO
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string PublicUrl { get; set;}
    }
}
