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
}
