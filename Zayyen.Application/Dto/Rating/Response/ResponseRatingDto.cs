namespace Zayyen.Application.Dto.Rating.Response
{
    public class ResponseRatingDto
    {
        public string UserId { get; set; } = string.Empty;

        public int ProductId { get; set; }

        public int RatingValue { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}