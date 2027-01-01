using Zayyen.Application.Dto.Rating.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Ratings.Commands.Add;

public class AddRatingCommandHandler : IRequestHandler<AddRatingCommand, Result<ResponseRatingDto>>
{
    private readonly IRatingRepository _ratingRepository;
    private readonly IProductRepository _productRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public AddRatingCommandHandler(
        IRatingRepository ratingRepository,
        IProductRepository productRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _ratingRepository = ratingRepository;
        _productRepository = productRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseRatingDto>> Handle(AddRatingCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseRatingDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var prod = await _productRepository.GetByIdAsync(request.ProductId,cancellationToken);
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseRatingDto>.NotFound("المستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseRatingDto>.BadRequest("مستخدم محظور");
        }
        if (prod == null)
        {
            return Result<ResponseRatingDto>.NotFound("المنتج غير موجود");
        }

        var rating = await _ratingRepository.GetUserRatingForProductAsync(userId, request.ProductId);
        if (!request.RatingValue.HasValue)
        {
            if (rating != null)
            {
                rating.RatingValue = null;
                await _ratingRepository.UpdateAsync(rating,cancellationToken);
            }
            return Result<ResponseRatingDto>.Success(null);
        }

        if (request.RatingValue <= 0 || request.RatingValue > 5)
        {
            return Result<ResponseRatingDto>.BadRequest("التقييم يجب يكون بين 1 و 5");
        }

        if (rating != null)
        {
            rating.RatingValue = request.RatingValue.Value;
            await _ratingRepository.UpdateAsync(rating,cancellationToken);
        }
        else
        {
            rating = new Rating
            {
                UserId = user.Id,
                ProductId = request.ProductId,
                RatingValue = request.RatingValue.Value,
                CreatedAt = DateTime.UtcNow
            };
            await _ratingRepository.AddAsync(rating,cancellationToken);
        }

        var res = new ResponseRatingDto
        {
            UserId = user.Id,
            ProductId = rating.ProductId,
            RatingValue = rating.RatingValue.Value,
            CreatedAt = rating.CreatedAt
        };

        return Result<ResponseRatingDto>.Success(res);

    }
}
