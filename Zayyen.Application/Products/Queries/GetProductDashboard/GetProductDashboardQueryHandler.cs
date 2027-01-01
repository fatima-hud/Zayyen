using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Products.Queries.GetProductDashboard
{
    public class GetProductDashboardQueryHandler : IRequestHandler<GetProductDashboardQuery, Result<ResponseProductDashboardDto>>
    {
        private readonly UserManager<User> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IProductRepository _productRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetProductDashboardQueryHandler(UserManager<User> userManager, IStoreRepository storeRepository, IProductRepository productRepository, ICurrentUserService currentUserService)
        {
            _userManager = userManager;
            _storeRepository = storeRepository;
            _productRepository = productRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ResponseProductDashboardDto>> Handle(GetProductDashboardQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId == null)
            {
                return Result<ResponseProductDashboardDto>.UnAuthorized("User not authenticated");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
            if (store == null)
            {
                return Result<ResponseProductDashboardDto>.NotFound("متجر غير موجود");
            }

            var pageNumber = request.PageNumber;
            var pageSize = request.PageSize;

            if (pageNumber <= 0)
            {
                pageNumber = 1;
            }

            if (pageSize <= 0)
            {
                pageSize = 10;
            }

            if (pageSize > 50)
            {
                pageSize = 50;
            }

            var ret = await _productRepository.GetProductDashboardsAsync(store.Id, pageNumber, pageSize);

            return Result<ResponseProductDashboardDto>.Success(ret);
        }
    }
}