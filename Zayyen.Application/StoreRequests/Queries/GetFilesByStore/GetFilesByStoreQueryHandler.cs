using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreRequests.Queries.GetFilesByStore
{
    public class GetFilesByStoreQueryHandler : IRequestHandler<GetFilesByStoreQuery, Result<ResponseGetFilesByStoreDto>>
    {

        private readonly UserManager<User> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IDocumentRepository _documentRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetFilesByStoreQueryHandler(UserManager<User> userManager, IStoreRepository storeRepository, IDocumentRepository documentRepository, ICurrentUserService currentUserService)
        {
            _userManager = userManager;
            _storeRepository = storeRepository;
            _documentRepository = documentRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ResponseGetFilesByStoreDto>> Handle(GetFilesByStoreQuery command, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId is null)
            {
                return Result<ResponseGetFilesByStoreDto>.UnAuthorized("User not authenticated");
            }
            var storeId = command.StoreId;

            var store = await _storeRepository.GetByIdAsync(storeId, cancellationToken);
            if (store == null)
            {
                return Result<ResponseGetFilesByStoreDto>.NotFound("متجر غير موجود");
            }

            var currentUser = await _userManager.FindByIdAsync(userId);
            if (currentUser == null)
            {
                return Result<ResponseGetFilesByStoreDto>.NotFound("مالك المتجر غير موجود");
            }

            var isSuperAdmin = await _userManager.IsInRoleAsync(currentUser, "SuperAdmin");
            if (userId != store.OwnerId && !isSuperAdmin)
            {
                return Result<ResponseGetFilesByStoreDto>.BadRequest("المستخدم غير مصرح له رؤية الملفات");
            }

            var frontImage = await _documentRepository.GetStoreDocumentByNationalIdFrontImageAsync(storeId);
            if (frontImage == null)
            {
                return Result<ResponseGetFilesByStoreDto>.NotFound("صورة الهوية الامامية غير موجودة");
            }

            var backImage = await _documentRepository.GetStoreDocumentByNationalIdBackImageAsync(storeId);
            if (backImage == null)
            {
                return Result<ResponseGetFilesByStoreDto>.NotFound("صورة الهوية الخلفية غير موجودة");
            }

            var license = await _documentRepository.GetStoreDocumentByStoreLicenseImageAsync(storeId);
            if (license == null)
            {
                return Result<ResponseGetFilesByStoreDto>.NotFound("صورة ترخيص المتجر غير موجودة");
            }

            var ret = new ResponseGetFilesByStoreDto
            {
                NationalIdFrontImage = frontImage.FilePath,
                NationalIdBackImage = backImage.FilePath,
                StoreLicenseImage = license.FilePath
            };

            return Result<ResponseGetFilesByStoreDto>.Success(ret);
        }


    }
}
