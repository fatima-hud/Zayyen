using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Products.Commands.Update
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, Result<ResponseUpdateProductDto>>
    {
        private readonly IProductRepository _productRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IStoreCategoryRepository _storeCategoryRepository;
        private readonly IImageService _imageService;

        public UpdateProductCommandHandler(IProductRepository productRepository, IStoreRepository storeRepository, ICurrentUserService currentUserService, ICategoryRepository categoryRepository, IStoreCategoryRepository storeCategoryRepository, IImageService imageService)
        {
            _productRepository = productRepository;
            _storeRepository = storeRepository;
            _currentUserService = currentUserService;
            _categoryRepository = categoryRepository;
            _storeCategoryRepository = storeCategoryRepository;
            _imageService = imageService;
        }

        public async Task<Result<ResponseUpdateProductDto>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if(string.IsNullOrEmpty(userId))
            {
                return Result<ResponseUpdateProductDto>.UnAuthorized("User not authenticated");
            }
            var prod = await _productRepository.GetByIdAsync(request.ProductId,cancellationToken);
            if (prod == null)
            {
                return Result<ResponseUpdateProductDto>.NotFound("منتج غير موجود");
            }

            var store = await _storeRepository.GetByIdAsync(prod.StoreId,cancellationToken);
            if (store == null)
            {
                return Result<ResponseUpdateProductDto>.NotFound("متجر غير موجود");
            }

            var adminId = store.OwnerId;
            if (adminId == null || adminId != userId)
            {
                return Result<ResponseUpdateProductDto>.UnAuthorized("هذا المستخدم ليس صاحب المتجر");
            }

            if (request.CategoryId.HasValue)
            {
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId.Value,cancellationToken);
                if (category == null)
                {
                    return Result<ResponseUpdateProductDto>.NotFound("فئة غير موجودة");
                }

                var isCategoryExistByStore = await _storeCategoryRepository.IsCategoryExistByStoreAsync(store.Id, category.Id,cancellationToken);
                if (!isCategoryExistByStore)
                {
                    return Result<ResponseUpdateProductDto>.BadRequest("الفئة غير موجودة في هذا المتجر");
                }
                prod.CategoryId = category.Id;
            }
            var oldImage = prod.Image;
            if (request.Image != null)
            {
                var img = await _imageService.UploadImageAsync(request.Image,cancellationToken);
                if (!img.IsSuccess)
                {
                    return Result<ResponseUpdateProductDto>.BadRequest( "فشل رفع الصورة");
                       
                }
               
                var newImage = img.Value!;
                prod.Image = newImage;
             
            }

            if (request.Price.HasValue)
            {
                prod.Price = request.Price.Value;
            }
            if (request.DiscountPercentage.HasValue)
            {
                prod.DiscountPercentage = request.DiscountPercentage.Value;
            }
            if (request.DiscountStartDate.HasValue)
            {
                prod.DiscountStartDate = request.DiscountStartDate.Value;
            }
            if (request.DiscountEndDate.HasValue)
            {
                prod.DiscountEndDate = request.DiscountEndDate.Value;
            }

            if (!string.IsNullOrEmpty(request.Name))
            {
                prod.Name = request.Name;
            }
            if (!string.IsNullOrEmpty(request.Description))
            {
                prod.Description = request.Description;
            }

            if (request.Occasion.HasValue)
            {
                prod.Occasion = request.Occasion.Value;
            }
            await _productRepository.UpdateAsync(prod, cancellationToken);
            if (request.Image != null)
            {
                await _imageService.DeleteImageAsync(oldImage);
            }
            var res = new ResponseUpdateProductDto
            {
                Id = prod.Id,
                Name = prod.Name,
                Description = prod.Description,
                StoreId = prod.StoreId,
                CategoryId = prod.CategoryId,
                Price = prod.Price,
                Image = prod.Image,
                DiscountPercentage = prod.DiscountPercentage,
                DiscountStartDate = prod.DiscountStartDate,
                DiscountEndDate = prod.DiscountEndDate,
                PriceAfterDiscount = prod.PriceAfterDiscount
            };

            return Result<ResponseUpdateProductDto>.Success(res);
        }
    }
}
