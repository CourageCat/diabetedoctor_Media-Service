namespace MediaService.Contract.Common.Messages;

public enum LikeMessage
{
    [Message("Thích bài viết thành công.", "post05")]
    LikePostSuccessfully,
    [Message("Hủy thích bài viết thành công.", "post06")]
    UnLikePostSuccessfully,
}
