using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Ratings.Queries.GetByUser;

public class GetProductRatingByUserQueryHandler : IRequestHandler<GetProductRatingByUserQuery, Result<int>>
{
    private readonly IRatingRepository _ratingRepository;
    private readonly IProductRepository _productRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public GetProductRatingByUserQueryHandler(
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

    public async Task<Result<int>> Handle(GetProductRatingByUserQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<int>.UnAuthorized("المستخدم غير مسجل الدخول");

        var prod = await _productRepository.GetByIdAsync(request.ProductId,cancellationToken);
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<int>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<int>.BadRequest("مستخدم محظور");
        }
        if (prod == null)
        {
            return Result<int>.NotFound("منتج غير موجود");
        }

        var rating = await _ratingRepository.GetUserRatingForProductAsync(userId, request.ProductId);
        if (rating == null) return Result<int>.Success(0);

        var res = rating.RatingValue ?? 0;
        return Result<int>.Success(res);

    }
}
