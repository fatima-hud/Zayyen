
namespace Zayyen.Application.Ratings.Queries.GetByUser;

public class GetProductRatingByUserQuery : IRequest<Result<int>>
{
    public int ProductId { get; set; }
}
