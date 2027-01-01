using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.CurrentUserService;
namespace Zayyen.Application.Products.Queries.GetAllDiscountProductByStore;

public class GetAllDiscountProductByStoreQueryHandler
    : IRequestHandler<GetAllDiscountProductByStoreQuery, Result<List<ResponseGetDiscountProductByStoreDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public GetAllDiscountProductByStoreQueryHandler(
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetDiscountProductByStoreDto>>> Handle( GetAllDiscountProductByStoreQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetDiscountProductByStoreDto>>.UnAuthorized("المستخدم غير مسجل الدخول");
               

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || user.IsDeleted)
            return Result<List<ResponseGetDiscountProductByStoreDto>>.NotFound("المستخدم غير موجود");
                

        if (user.IsBanned)
            return Result<List<ResponseGetDiscountProductByStoreDto>>
                .BadRequest("المستخدم محظور");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
            

        if (store == null)
            return Result<List<ResponseGetDiscountProductByStoreDto>>.NotFound("المتجر غير موجود");
                
        var products = await _productRepository.GetAllDiscountProductsByStoreAsync(store.Id, cancellationToken);
           

        var res = products.Select(x => new ResponseGetDiscountProductByStoreDto
        {
            Id = x.Id,
            Name = x.Name,
            Price = x.Price,
            PriceAfterDiscount = x.PriceAfterDiscount,
            DiscountPercentage = x.DiscountPercentage,
            DiscountStartDate = x.DiscountStartDate,
            DiscountEndDate = x.DiscountEndDate,
            Image = x.Image
        }).ToList();

        return Result<List<ResponseGetDiscountProductByStoreDto>>.Success(res);
    }
}