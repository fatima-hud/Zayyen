namespace Zayyen.Application.Dto.Comment.Response
{
    public class ResponseGetCommentDto
    {
        public int CommentId { get; set; }

        public string UserId { get; set; } = null!;

        public string UserFullName { get; set; } = string.Empty;

        public string UserImage { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
