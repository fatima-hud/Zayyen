using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Product.Request;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.ProductImages
{
    public class ProductImageService : IProductImageService
    {
        private readonly IProductImageRepository _imageRepository;
        private readonly IProductRepository _productRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<User> _userManager;
        private readonly IImageService _imageService;

        public ProductImageService(
            IProductImageRepository imageRepository,
            IProductRepository productRepository,
            IStoreRepository storeRepository,
            UserManager<User> userManager,
            IImageService imageService)
        {
            _imageRepository = imageRepository;
            _productRepository = productRepository;
            _storeRepository = storeRepository;
            _userManager = userManager;
            _imageService = imageService;
        }

        private static ResponseProductImageDto Map(ProductImage i) => new()
        {
            Id = i.Id,
            ProductId = i.ProductId,
            Color = i.Color,
            ColorHexCode = i.ColorHexCode,
            ImageUrl = i.ImageUrl,
            IsMain = i.IsMain,
            SortOrder = i.SortOrder
        };

        // فحص مشترك: المستخدم فعّال وصاحب متجر المنتج
        private async Task<Result> CheckOwnerAsync(string userId, int productId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted) return Result.NotFound("المستخدم غير موجود");
            if (user.IsBanned) return Result.BadRequest("المستخدم محظور");

            var store = await _storeRepository.GetStoreByAdminAsync(userId);
            if (store == null) return Result.NotFound("المتجر غير موجود");

            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return Result.NotFound("المنتج غير موجود");
            if (product.StoreId != store.Id) return Result.BadRequest("المستخدم ليس صاحب المتجر");

            return Result.Success("ok");
        }

        public async Task<Result<List<ResponseProductImageDto>>> GetByProductAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return Result<List<ResponseProductImageDto>>.NotFound("المنتج غير موجود");

            var images = await _imageRepository.GetByProductAsync(productId);
            return Result<List<ResponseProductImageDto>>.Success(images.Select(Map).ToList());
        }

        // إضافة صورة إضافية للون موجود (الصورة الأولى بالنظام بتنضاف من ProductColorService.AddAsync)
        public async Task<Result<ResponseProductImageDto>> AddAsync(string userId, int productId, RequestAddProductImageDto request,CancellationToken cancellationToken)
        {
            var check = await CheckOwnerAsync(userId, productId);
            if (!check.IsSuccess) return Result<ResponseProductImageDto>.BadRequest("لا يمكن تنفيذ العملية");

            var color = request.Color.ToLower().Trim();
            var existing = await _imageRepository.GetByColorAsync(productId, color);
            if (existing.Count == 0)
                return Result<ResponseProductImageDto>.NotFound("اللون غير موجود، أضيفيه أولاً");

            var uploaded = await _imageService.UploadImageAsync(request.Image);
            if (uploaded == null)
                return Result<ResponseProductImageDto>.BadRequest("لا يمكن رفع الصورة");

            var img = new ProductImage
            {
                ProductId = productId,
                Color = color,
                ColorHexCode = existing[0].ColorHexCode,
                ImageUrl = uploaded.Value,
                IsMain = false,
                SortOrder = existing.Max(e => e.SortOrder) + 1
            };

            await _imageRepository.AddAsync(img,cancellationToken);
            return Result<ResponseProductImageDto>.Success(Map(img));
        }

        // جعل صورة هي الرئيسية للونها
        public async Task<Result> SetMainAsync(string userId, int imageId)
        {
            var image = await _imageRepository.GetByIdAsync(imageId);
            if (image == null) return Result.NotFound("الصورة غير موجودة");

            var check = await CheckOwnerAsync(userId, image.ProductId);
            if (!check.IsSuccess) return check;

            var sameColor = await _imageRepository.GetByColorAsync(image.ProductId, image.Color);
            foreach (var i in sameColor) i.IsMain = (i.Id == imageId);

            await _imageRepository.SaveChangesAsync();
            return Result.Success("تم التعديل");
        }

        // حذف صورة (إذا كانت الرئيسية، أول صورة تانية بتصير رئيسية. وما بنحذف آخر صورة بهاللون)
        public async Task<Result> DeleteAsync(string userId, int imageId)
        {
            var image = await _imageRepository.GetByIdAsync(imageId);
            if (image == null) return Result.NotFound("الصورة غير موجودة");

            var check = await CheckOwnerAsync(userId, image.ProductId);
            if (!check.IsSuccess) return check;

            var sameColor = await _imageRepository.GetByColorAsync(image.ProductId, image.Color);
            if (sameColor.Count <= 1)
                return Result.BadRequest("لا يمكن حذف آخر صورة للون، احذفي اللون كله بدلاً من ذلك");

            image.IsDeleted = true;
            if (image.IsMain)
            {
                var next = sameColor.Where(i => i.Id != imageId).OrderBy(i => i.SortOrder).First();
                next.IsMain = true;
                image.IsMain = false;
            }

            await _imageRepository.SaveChangesAsync();
            return Result.Success("تم الحذف");
        }
    }
}