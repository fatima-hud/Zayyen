using Microsoft.Extensions.Logging;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;
using Zayyen.Core.Helping;

namespace Zayyen.Application.StoreRequests.Commands.AddStoreRequest
{
    public class AddStoreRequestCommandHandler : IRequestHandler<AddStoreRequestCommand, Result<ResponseRequestStoreDto>>
    {

        private readonly IUserRepository _userRepository;
        private readonly UserManager<User> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IDocumentRepository _documentRepository;
        private readonly IImageService _imageService;
        private readonly ICurrentUserService _currentUserService;
        private readonly ILogger<AddStoreRequestCommandHandler> _logger;

        public AddStoreRequestCommandHandler(IUserRepository userRepository, UserManager<User> userManager, IStoreRepository storeRepository, IDocumentRepository documentRepository, IImageService imageService, ICurrentUserService currentUserService, ILogger<AddStoreRequestCommandHandler> logger)
        {
            _userRepository = userRepository;
            _userManager = userManager;
            _storeRepository = storeRepository;
            _documentRepository = documentRepository;
            _imageService = imageService;
            _currentUserService = currentUserService;
            _logger = logger;
        }

        public async Task<Result<ResponseRequestStoreDto>> Handle(AddStoreRequestCommand request, CancellationToken cancellationToken)
        {


            using var trans = await _storeRepository.BeginTransactionAsync();
            try
            {
                var userId = _currentUserService.UserId;
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.NotFound("مستخدم غير موجود");
                }

                if (user.IsBanned)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("مستخدم محظور");
                }
                if (!user.EmailConfirmed)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("الايميل غير مؤكد");
                }

             
                var isUserHasPending = await _storeRepository.IsUserHasPendingStoreAsync(userId);
                if (isUserHasPending)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("المستخدم لديه طلب مسبقا");
                }

                if (user.BirthDate < BirthDateSettings.minDate || user.BirthDate > BirthDateSettings.maxDate)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("تاريخ الميلاد غير صحيح");
                }

                var age = DateTime.Today.Year - user.BirthDate.Year;
                if (user.BirthDate.Date > DateTime.Today.AddYears(-age)) age--;
                if (age < 18)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("عمر المستخدم يجب ان يكون على الاقل 18 سنة");
                }

                var name = request.StoreName.Trim().ToLower();
                var storeNameExists = await _storeRepository.IsNameExistAsync(name);
                if (storeNameExists)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("اسم المتجر مستخدم مسبقا");
                }


                var phoneNumber = request.PhoneNumber.Trim();

                var isPhoneNumberExistByStore = await _storeRepository.IsPhoneNumberExistAsync(phoneNumber);
                if (isPhoneNumberExistByStore)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("رقم الهاتف موجود مسبقا");
                }

                var isPhoneNumberExistByUser = await _userRepository.GetUserByPhoneNumberAsync(phoneNumber);
                if (isPhoneNumberExistByUser != null && isPhoneNumberExistByUser.Id != userId)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("رقم الهاتف موجود مسبقا");
                }

                var email = request.Email.Trim().ToLower();
                var existUser = await _userManager.FindByEmailAsync(email);
                if (existUser != null && existUser.Id != userId)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("الايميل موجود مسبقا");
                }

                var isEmailExistByStore = await _storeRepository.IsEmailExistAsync(email);
                if (isEmailExistByStore)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("الايميل موجود مسبقا");
                }

                var store = new Store
                {
                    OwnerId = user.Id,
                    StoreName = request.StoreName.Trim(),
                    Description = request.Description.Trim(),
                    Address = request.Address.Trim(),
                    WorkingHoursStart = request.WorkingHoursStart,
                    WorkingHoursEnd = request.WorkingHoursEnd,
                    StoreStatus = enStoreStatus.Pending,
                    Email = request.Email.Trim(),
                    PhoneNumber = request.PhoneNumber.Trim(),
                };

                var featuredImage = await _imageService.UploadImageAsync(request.FeaturedImage, cancellationToken);
                if (featuredImage == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("فشل في تحميل صورة الغلاف");
                }
                store.FeaturedImage = featuredImage.Value;

                var logo = await _imageService.UploadImageAsync(request.Logo, cancellationToken);
                if (logo == null)
                {
                    await _imageService.DeleteImageAsync(featuredImage.Value);
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("فشل في تحميل صورة شعار المتجر");
                }
                store.Logo = logo.Value;

                await _storeRepository.AddAsync(store, cancellationToken);

                var nationalIdFrontImage = await _imageService.UploadImageAsync(request.NationalIdFrontImage, cancellationToken);
                if (nationalIdFrontImage == null)
                {
                    await _imageService.DeleteImageAsync(featuredImage.Value);
                    await _imageService.DeleteImageAsync(logo.Value);
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("فشل في تحميل صورة الهوية الامامية");
                }
                var documentNationalIdFront = new Document
                {
                    StoreId = store.Id,
                    OwnerType = enDocumentOwnerType.Store,
                    FilePath = nationalIdFrontImage.Value,
                    FileType = enFileDocumentType.NationalIdFrontImage,
                };

                var nationalIdBackImage = await _imageService.UploadImageAsync(request.NationalIdBackImage, cancellationToken);
                if (nationalIdBackImage == null)
                {
                    await _imageService.DeleteImageAsync(featuredImage.Value);
                    await _imageService.DeleteImageAsync(logo.Value);
                    await _imageService.DeleteImageAsync(nationalIdFrontImage.Value);
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("فشل في تحميل صورة الهوية الخلفية");
                }
                var documentNationalIdBack = new Document
                {
                    StoreId = store.Id,
                    OwnerType = enDocumentOwnerType.Store,
                    FilePath = nationalIdBackImage.Value,
                    FileType = enFileDocumentType.NationalIdBackImage,
                };

                var storeLicense = await _imageService.UploadImageAsync(request.StoreLicense, cancellationToken);
                if (storeLicense == null)
                {
                    await _imageService.DeleteImageAsync(featuredImage.Value);
                    await _imageService.DeleteImageAsync(logo.Value);
                    await _imageService.DeleteImageAsync(nationalIdFrontImage.Value);
                    await _imageService.DeleteImageAsync(nationalIdBackImage.Value);
                    await trans.RollbackAsync();
                    return Result<ResponseRequestStoreDto>.BadRequest("فشل في تحميل صورة ترخيص المتجر");
                }
                var documentStoreLicense = new Document
                {
                    StoreId = store.Id,
                    OwnerType = enDocumentOwnerType.Store,
                    FilePath = storeLicense.Value,
                    FileType = enFileDocumentType.StoreLicense,
                };

                await _documentRepository.AddAsync(documentNationalIdFront, cancellationToken);
                await _documentRepository.AddAsync(documentNationalIdBack, cancellationToken);
                await _documentRepository.AddAsync(documentStoreLicense, cancellationToken);
                await trans.CommitAsync();

                var ret = new ResponseRequestStoreDto
                {
                    RequestId = store.Id,
                    StoreName = request.StoreName,
                    Status = enStoreStatus.Pending,
                    CreatedAt = store.CreatedAt,
                };

                return Result<ResponseRequestStoreDto>.Success(ret);
            }
            catch (Exception ex)
            {

                await trans.RollbackAsync();
                _logger.LogError(ex, "Failed to add store request");
                return Result<ResponseRequestStoreDto>.Failure($"حدث خطا داخلي ");
            }
        }


    }
}
