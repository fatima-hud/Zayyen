using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetAllClothingItemByProductQuery;

public sealed class GetAllClothingItemByProductQueryHandler : IRequestHandler<GetAllClothingItemByProductQuery, Result<List<ResponseGetClothingItemDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductVariantRepository _productVariantRepository;

    public GetAllClothingItemByProductQueryHandler(
        IProductRepository productRepository,
        IProductImageRepository productImageRepository,
        IProductVariantRepository productVariantRepository)
    {
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
        _productVariantRepository = productVariantRepository;
    }

    public async Task<Result<List<ResponseGetClothingItemDto>>> Handle(GetAllClothingItemByProductQuery command, CancellationToken cancellationToken)
    {
        var productId = command.productId;

        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        if (product == null)
            return Result<List<ResponseGetClothingItemDto>>.NotFound("المنتج غير موجود");

        var images = await _productImageRepository.GetByProductAsync(productId);
        // غير المحذوفة
        var variants = await _productVariantRepository.GetByProductAsync(productId);
        // غير المحذوفة

        // الألوان = الألوان الموجودة بالصور، مرتبة، والرئيسية أولاً
        var result = images
            .GroupBy(i => i.Color)
            .Select(g =>
            {
                var main = g.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).First();
                return new ResponseGetClothingItemDto
                {
                    Id = main.Id, // ← "colorId" للواجهة
                    Color = main.Color,
                    ColorHexCode = main.ColorHexCode,
                    Image = main.ImageUrl,
                    ProductSizes = variants
                        .Where(v => v.Color == g.Key)
                        .Select(v => new ResponseGetAllSizeDto
                        {
                            ProductVariantId = v.Id,
                            Size = v.Size,
                            IsFoundProduct = v.IsFoundProduct
                        }).ToList()
                };
            })
            .ToList();

        return Result<List<ResponseGetClothingItemDto>>.Success(result);

    }
}
