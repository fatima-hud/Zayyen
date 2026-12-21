
using MediatR;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;
using Zayyen.Core.Results;

namespace Zayyen.Application.Products.Commands.Create
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Result<ResponseProductDetailsDto>>

    {
        private readonly IProductRepository _productRepository;
        private readonly IImageService _imageService;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IStoreCategoryRepository _storeCategoryRepository;
        private readonly UserManager<User> _userManager;

        public CreateProductCommandHandler(
            IProductRepository productRepository,
            IImageService imageService,
            ICategoryRepository categoryRepository,
            IStoreRepository storeRepository,
            IStoreCategoryRepository storeCategoryRepository,
            UserManager<User> userManager)
        {
            _productRepository = productRepository;
            _imageService = imageService;
            _categoryRepository = categoryRepository;
            _storeRepository = storeRepository;
            _storeCategoryRepository = storeCategoryRepository;
            _userManager = userManager;
        }

        public async Task<Result<ResponseProductDetailsDto>> Handle(
            CreateProductCommand request,
            CancellationToken cancellationToken)
        {
            var trans = await _productRepository.BeginTransactionAsync();

            try
            {
                // Check User
                var admin = await _userManager.FindByIdAsync(request.UserId);

                if (admin == null || admin.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseProductDetailsDto>.BadRequest(
                        "المستخدم غير موجود");
                }

                // Get Store
                var store = await _storeRepository.GetStoreByAdminAsync(request.UserId);

                if (store == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseProductDetailsDto>.NotFound(
                        "المستخدم ليس لديه متجر");
                }

                // Check Category
                var category = await _categoryRepository.GetByIdAsync(
                    request.Request.CategoryId);

                if (category == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseProductDetailsDto>.NotFound(
                        "الفئة غير موجودة");
                }

                // Check Store Category
                var isCategoryExistByStore =
                    await _storeCategoryRepository.IsCategoryExistByStoreAsync(
                        store.Id,
                        category.Id);

                if (!isCategoryExistByStore)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseProductDetailsDto>.NotFound(
                        "هذه الفئة غير موجودة في هذا المتجر");
                }

                // Check Discount
                var hasDiscount =
                    request.Request.DiscountPrecentage.HasValue ||
                    request.Request.DiscountStartDate.HasValue ||
                    request.Request.DiscountEndDate.HasValue;

                if (hasDiscount)
                {
                    if (!request.Request.DiscountPrecentage.HasValue ||
                        request.Request.DiscountPrecentage.Value <= 0 ||
                        !request.Request.DiscountStartDate.HasValue ||
                        !request.Request.DiscountEndDate.HasValue)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseProductDetailsDto>.BadRequest(
                            "حقول الخصم مطلوبة");
                    }

                    if (request.Request.DiscountEndDate.Value <=
                        request.Request.DiscountStartDate.Value)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseProductDetailsDto>.BadRequest(
                            "تاريخ نهاية الخصم يجب أن يكون بعد تاريخ البداية");
                    }
                }

                // Upload Image
                var image = await _imageService.UploadImageAsync(
                    request.Request.Image);

                if (image == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseProductDetailsDto>.BadRequest(
                        "لا يمكن تحميل الصورة");
                }

                // Create Product
                var prod = new Product
                {
                    Name = request.Request.Name,
                    Description = request.Request.Description,
                    Price = request.Request.Price,

                    StoreId = store.Id,
                    CategoryId = request.Request.CategoryId,

                    Season = request.Request.Season,
                    Gender = request.Request.Gender,
                    Type = request.Request.Type,
                    Occasion = request.Request.Occasion,

                    Image = image.Value,

                    DiscountPercentage = request.Request.DiscountPrecentage,
                    DiscountStartDate = request.Request.DiscountStartDate,
                    DiscountEndDate = request.Request.DiscountEndDate
                };

                await _productRepository.AddAsync(prod,cancellationToken);

                // Response
                var res = new ResponseProductDetailsDto
                {
                    Id = prod.Id,
                    Name = prod.Name,
                    Description = prod.Description,

                    StoreId = prod.StoreId,
                    CategoryId = prod.CategoryId,

                    Price = prod.Price,
                    Occasion = prod.Occasion,
                    Image = prod.Image,

                    DiscountPercentage = prod.DiscountPercentage,
                    DiscountStartDate = prod.DiscountStartDate,
                    DiscountEndDate = prod.DiscountEndDate,

                    PriceAfterDiscount = prod.PriceAfterDiscount
                };

                await trans.CommitAsync();

                return Result<ResponseProductDetailsDto>.Success(res);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();

                return Result<ResponseProductDetailsDto>.Failure(
                    $"حدث خطأ داخلي: {ex.Message}",
                    failureType: ResultFailureType.InternalError);
            }
        }
    }
}
