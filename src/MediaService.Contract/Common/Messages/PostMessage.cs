namespace MediaService.Contract.Common.Messages;

public enum PostMessage
{
    [Message("Tạo nháp bài viết thành công.", "post_01")]
    CreateDraftPostSuccessfully,
    [Message("Tạo bài viết thành công.", "post_01")]
    CreatePostSuccessfully,
    [Message("Cập nhật bài viết thành công.", "post_02")]
    UpdatePostSuccessfully,
    [Message("Toàn bộ bài viết:", "post_03")]
    GetAllPostsSuccessfully,
    [Message("Toàn bộ bài viết có lượt xem cao nhất:", "post_04")]
    GetTopViewPostsSuccessfully,
    [Message("Chi tiết bài viết:", "post_05")]
    GetPostByIdSuccessfully,
    [Message("Toàn bộ bài viết từ danh sách yêu thích: ", "post_06")]
    GetAllPostsFromBookMarkSuccessfully,
    [Message("Toàn bộ bài viết đã thích: ", "post_07")]
    GetAllLikePostsSuccessfully,
    [Message("Xuất bản bài viết thành công.", "post_08")]
    PublishedPostSuccessfully,
    [Message("Duyệt bài viết thành công.", "post_09")]
    ApprovedPostSuccessfully,
    [Message("Từ chối bài viết thành công.", "post_10")]
    RejectedPostSuccessfully,
    
    [Message("Không tìm thấy bài viết!", "post_error_01")]
    PostNotFoundException,
    [Message("Bài viết đã được xuất bản!", "post_error_02")]
    PostHasAlreadyBeenPublishedException,
    [Message("Bài viết đã được xem xét!", "post_error_03")]
    PostHasAlreadyBeenReviewedException,
    [Message("Bài viết chưa được xuất bản!", "post_error_04")]
    PostIsDraftedException,
    [Message("Bài viết này không phải của bạn!", "post_error_05")]
    PostIsNotBelongToStaffException,
    
}
