using Zayyen.Application.Dto.Rating.Request;
using Zayyen.Application.Dto.Rating.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Ratings
 {
    public interface IRatingService
     {
        Task <Result <ResponseRatingDto >> AddRatingAsync(string userId, RequestRatingDto dto,CancellationToken cancellationToken);
        Task <Result <int >> GetProductRatingByUserAsync(string userId, int productId);
    }
}
