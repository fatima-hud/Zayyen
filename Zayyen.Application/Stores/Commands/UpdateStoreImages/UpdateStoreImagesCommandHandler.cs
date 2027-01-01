using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.Stores.Commands.UpdateStoreImages
{
    public class UpdateStoreImagesCommandHandler : IRequestHandler<UpdateStoreImagesCommand, Result<ResponseGetStoreImagesDto>>
    {

        private readonly IStoreRepository _storeRepository;
        private readonly IImageService _imageService;
        private readonly UserManager<User> _userManager;
        private readonly ICurrentUserService _currentUserService;

        public UpdateStoreImagesCommandHandler(IStoreRepository storeRepository, IImageService imageService, UserManager<User> userManager,ICurrentUserService currentUserService)
        {
            _storeRepository = storeRepository;
            _imageService = imageService;
            _userManager = userManager;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ResponseGetStoreImagesDto>> Handle(UpdateStoreImagesCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            using var trans = await _storeRepository.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return Result<ResponseGetStoreImagesDto>.NotFound("مستخدم غير موجود");
                }
                if (user.IsBanned)
                {
                    return Result<ResponseGetStoreImagesDto>.BadRequest("مستخدم محظور");
                }
                if (!user.EmailConfirmed)
                {
                    return Result<ResponseGetStoreImagesDto>.BadRequest("الايميل غير مؤكد");
                }

                var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
                if (store == null)
                {
                    return Result<ResponseGetStoreImagesDto>.BadRequest("ليس مصرح لك الوصول للمتجر");
                }

                if (request.Logo != null)
                {
                    var logo = await _imageService.UploadImageAsync(request.Logo, cancellationToken);
                    if (!logo.IsSuccess)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseGetStoreImagesDto>.BadRequest("فشل رفع الشعار");
                    }
                    if (!string.IsNullOrEmpty(store.Logo))
                    {
                        await _imageService.DeleteImageAsync(store.Logo);
                    }
                    store.Logo = logo.Value;
                }

                if (request.FeaturedImage != null)
                {
                    var featuredImage = await _imageService.UploadImageAsync(request.FeaturedImage, cancellationToken);
                    if (!featuredImage.IsSuccess)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseGetStoreImagesDto>.BadRequest("فشل رفع الصورة الاساسية");
                    }
                    if (!string.IsNullOrEmpty(store.FeaturedImage))
                    {
                        await _imageService.DeleteImageAsync(store.FeaturedImage);
                    }
                    store.FeaturedImage = featuredImage.Value;
                }

                await _storeRepository.SaveChangesAsync();
                await trans.CommitAsync();

                var ret = new ResponseGetStoreImagesDto
                {
                    Logo = store.Logo,
                    FeaturedImage = store.FeaturedImage
                };

                return Result<ResponseGetStoreImagesDto>.Success(ret);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<ResponseGetStoreImagesDto>.Failure(ex.Message);
            }
        }


    }
}
