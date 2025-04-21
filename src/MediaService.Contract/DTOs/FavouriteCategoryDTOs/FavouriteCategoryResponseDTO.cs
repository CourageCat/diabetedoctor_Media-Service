namespace MediaService.Contract.DTOs.FavouriteCategoryDTOs;
public static class FavouriteCategoryResponseDTO
{
    public class PostDTO
    {       
        public string Id { get; set; }
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
        public UserDTO User { get; set; }
    }
    public class CategoryDTO
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
    }

    public class UserDTO
    {
        public string Id { get; set; }
        public string FullName { get; set; }
        public string ImageUrl { get; set; }
    }
}
