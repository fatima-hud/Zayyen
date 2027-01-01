
using MediatR;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;
using Zayyen.Core.Results;

namespace Zayyen.Application.Products.Commands.Add
{
    public class AddProductCommandHandler : IRequestHandler<AddProductCommand, Result<ResponseProductDetailsDto>>

    {
        private readonly IProductRepository _productRepository;
        private readonly IImageService _imageService;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly IStoreCategoryRepository _storeCategoryRepository;
        private readonly ICurrentUserService _currentUserService;

        public AddProductCommandHandler(IProductRepository productRepository, IImageService imageService, ICategoryRepository categoryRepository, IStoreRepository storeRepository, IStoreCategoryRepository storeCategoryRepository, ICurrentUserService currentUserService)
        {
            _productRepository = productRepository;
            _imageService = imageService;
            _categoryRepository = categoryRepository;
            _storeRepository = storeRepository;
            _storeCategoryRepository = storeCategoryRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ResponseProductDetailsDto>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
                var adminId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(adminId))
            {
                return Result<ResponseProductDetailsDto>.UnAuthorized("User not authenticated");
            }
            
                var store = await _storeRepository.GetStoreByAdminAsync(adminId,request.StoreId,cancellationToken);
                if (store == null)
                {
                    return Result<ResponseProductDetailsDto>.NotFound("المتجر غير موجود أو لا تملك صلاحية الوصول إليه");
                       
                }
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId,cancellationToken);
                if (category == null)
                {
                    return Result<ResponseProductDetailsDto>.NotFound("الفئة غير موجودة");
                        
                }

                var isCategoryExistByStore = await _storeCategoryRepository.IsCategoryExistByStoreAsync( store.Id,category.Id,cancellationToken);
                if (!isCategoryExistByStore)
                {
                    return Result<ResponseProductDetailsDto>.NotFound( "هذه الفئة غير موجودة في هذا المتجر");
                       
                }

                var image = await _imageService.UploadImageAsync(request.Image,cancellationToken);
                if (image == null)
                {
                   
                return Result<ResponseProductDetailsDto>.BadRequest( "لا يمكن تحميل الصورة");

            }
            try
            {
                var prod = new Product
                {
                    Name = request.Name,
                    Description = request.Description,
                    Price = request.Price,
                    StoreId = store.Id,
                    CategoryId = request.CategoryId,
                    Season = request.Season,
                    Gender = request.Gender,
                    Type = request.Type,
                    Occasion = request.Occasion,
                    Image = image.Value,
                    DiscountPercentage = request.DiscountPrecentage,
                    DiscountStartDate = request.DiscountStartDate,
                    DiscountEndDate = request.DiscountEndDate
                };

                await _productRepository.AddAsync(prod, cancellationToken);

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
                return Result<ResponseProductDetailsDto>.Success(res);
            }
            catch (Exception ex)
            {
                await _imageService.DeleteImageAsync(image.Value);

                return Result<ResponseProductDetailsDto>.Failure(
                    "حدث خطأ أثناء إضافة المنتج",
                    failureType: ResultFailureType.InternalError);
            }
        }  
        
    }
}
