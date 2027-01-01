using Zayyen.Application.Dto.Rating.Response;

namespace Zayyen.Application.Ratings.Commands.Add;

public class AddRatingCommand : IRequest<Result<ResponseRatingDto>>
{
    public int ProductId { get; set; }
    public int? RatingValue { get; set; }
}
