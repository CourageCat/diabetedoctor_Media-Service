namespace MediaService.Contract.Common.Messages;

public enum PostMessage
{
    [Message("Tạo bài viết thành công.", "post_01")]
    CreatePostSuccessfully,
    [Message("Toàn bộ bài viết:", "post_02")]
    GetAllPostsSuccessfully,
    [Message("Toàn bộ bài viết có lượt xem cao nhất:", "post_03")]
    GetTopViewPostsSuccessfully,
    [Message("Chi tiết bài viết:", "post_04")]
    GetPostByIdSuccessfully,
    [Message("Toàn bộ bài viết từ danh sách yêu thích: ", "post_05")]
    GetAllPostsFromBookMarkSuccessfully,
    [Message("Toàn bộ bài viết đã thích: ", "post_06")]
    GetAllLikePostsSuccessfully,
    [Message("Xuất bản bài viết thành công.", "post_07")]
    PublishedPostSuccessfully,
    [Message("Duyệt bài viết thành công.", "post_08")]
    ApprovedPostSuccessfully,
    [Message("Từ chối bài viết thành công.", "post_09")]
    RejectedPostSuccessfully,
    
    [Message("Không tìm thấy bài viết!", "post_error_01")]
    PostNotFoundException,
    [Message("Bài viết đã được xuất bản!", "post_error_02")]
    PostHasAlreadyBeenPublishedException,
    [Message("Bài viết đã được xem xét!", "post_error_03")]
    PostHasAlreadyBeenReviewedException,
    [Message("Bài viết chưa được xuất bản!", "post_error_04")]
    PostIsDraftedException,
    
}
