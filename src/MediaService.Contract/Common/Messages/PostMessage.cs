namespace MediaService.Contract.Common.Messages;

public enum PostMessage
{
    [Message("Tạo bài viết thành công.", "post01")]
    CreatePostSuccessfully,
    [Message("Toàn bộ bài viết:", "post02")]
    GetAllPostsSuccessfully,
    [Message("Không tìm thấy bài viết!", "post03")]
    PostNotFoundException,
    [Message("Chi tiết bài viết:", "post04")]
    GetPostByIdSuccessfully,
    [Message("Thích bài viết thành công.", "post05")]
    LikePostSuccessfully,
    [Message("Hủy thích bài viết thành công.", "post06")]
    UnLikePostSuccessfully,
}
