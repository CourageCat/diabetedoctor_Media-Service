namespace MediaService.Contract.Common.Messages;

public enum PostMessage
{
    [Message("Tạo bài viết thành công.", "post01")]
    CreatePostSuccessfully,
    [Message("Toàn bộ bài viết:", "post02")]
    GetAllPostsSuccessfully,
    [Message("Toàn bộ bài viết có lượt xem cao nhất:", "post03")]
    GetTopViewPostsSuccessfully,
    [Message("Không tìm thấy bài viết!", "post04")]
    PostNotFoundException,
    [Message("Chi tiết bài viết:", "post05")]
    GetPostByIdSuccessfully,
    [Message("Toàn bộ bài viết từ danh sách yêu thích: ", "bookmark04")]
    GetAllPostsFromBookMarkSuccessfully,
    [Message("Toàn bộ bài viết đã thích: ", "bookmark04")]
    GetAllLikePostsSuccessfully,
}
