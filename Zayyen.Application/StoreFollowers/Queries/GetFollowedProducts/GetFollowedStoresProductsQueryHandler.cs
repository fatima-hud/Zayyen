using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreFollowers.Queries.GetFollowedProducts;

public class GetFollowedStoresProductsQueryHandler : IRequestHandler<GetFollowedStoresProductsQuery, Result<List<ResponseGetProductsFollowerDto>>>
{
    private readonly IStoreFollowerRepository _storeFollowerRepository;
    private readonly UserManager<User> _userManager;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetFollowedStoresProductsQueryHandler(
        IStoreFollowerRepository storeFollowerRepository,
        UserManager<User> userManager,
        IProductRepository productRepository,
        ICurrentUserService currentUserService)
    {
        _storeFollowerRepository = storeFollowerRepository;
        _userManager = userManager;
        _productRepository = productRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetProductsFollowerDto>>> Handle(GetFollowedStoresProductsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetProductsFollowerDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<List<ResponseGetProductsFollowerDto>>.NotFound("المستخدم غير موجود");
        }

        var productsByFollowStores = await _storeFollowerRepository.GetProductsofStoreFollowerByUserIdAsync(userId);
        var products = new List<ResponseGetProductsFollowerDto>();
        if (!productsByFollowStores.Any())
        {
            return Result<List<ResponseGetProductsFollowerDto>>.Success(products);
        }

        var ret = new List<ResponseGetProductsFollowerDto>();
        foreach (var product in productsByFollowStores)
        {
            var rating = await _productRepository.GetRatingAsync(product.Id,cancellationToken);
            var res = new ResponseGetProductsFollowerDto
            {
                Id = product.Id,
                StoreId = product.StoreId,
                StoreName = product.Store.StoreName,
                Name = product.Name,
                Image = product.Image,
                CategoryId = product.CategoryId,
                Description = product.Description,
                DiscountStartDate = product.DiscountStartDate,
                DiscountEndDate = product.DiscountEndDate,
                DiscountPercentage = product.DiscountPercentage,
                PriceAfterDiscount = product.PriceAfterDiscount,
                Rating = rating,
                Price = product.Price
            };
            ret.Add(res);
        }

        return Result<List<ResponseGetProductsFollowerDto>>.Success(ret);

    }
}
