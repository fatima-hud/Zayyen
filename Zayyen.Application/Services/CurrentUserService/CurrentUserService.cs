using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Zayyen.Application.Services.CurrentUserService
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly UserManager<User> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IProductRepository _productRepository;
        private string? _userId;

        public void SetUserId(string userId) => _userId = userId;

      

        public CurrentUserService(IHttpContextAccessor httpContextAccessor, UserManager<User> userManager, IStoreRepository storeRepository, IProductRepository productRepository)
        {
            _httpContextAccessor = httpContextAccessor;
            _userManager = userManager;
            _storeRepository = storeRepository;
            _productRepository = productRepository;
        }


        public string? UserId =>
           _userId ?? _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);


        public async Task<Result> CheckOwnerAsync(string userId, int productId, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return Result.NotFound("المستخدم غير موجود");
            if (user.IsBanned) return Result.BadRequest("المستخدم محظور");

            var stores = await _storeRepository.GetAllStoresByAdminAsync(userId, cancellationToken);
            if (stores == null || stores.Count == 0) return Result.NotFound("المتجر غير موجود");

            var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
            if (product == null) return Result.NotFound("المنتج غير موجود");
            if (stores.Any(s => s.Id == product.StoreId) == false) return Result.BadRequest("المستخدم ليس صاحب المتجر");

            return Result.Success("ok");
        }

       
    }
}
