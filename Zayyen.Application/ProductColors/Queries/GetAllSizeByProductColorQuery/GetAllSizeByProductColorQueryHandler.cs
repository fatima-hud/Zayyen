using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetAllSizeByProductColorQuery;

public sealed class GetAllSizeByProductColorQueryHandler : IRequestHandler<GetAllSizeByProductColorQuery, Result<List<ResponseGetAllSizeDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductVariantRepository _productVariantRepository;

    public GetAllSizeByProductColorQueryHandler(
        IProductRepository productRepository,
        IProductVariantRepository productVariantRepository)
    {
        _productRepository = productRepository;
        _productVariantRepository = productVariantRepository;
    }

    public async Task<Result<List<ResponseGetAllSizeDto>>> Handle(GetAllSizeByProductColorQuery command, CancellationToken cancellationToken)
    {
        var productId = command.productId;
        var color = command.color;

        var product = await _productRepository.GetByIdAsync(productId, cancellationToken);
        if (product == null)
            return Result<List<ResponseGetAllSizeDto>>.NotFound("المنتج غير موجود");

        var colorL = color.ToLower().Trim();
        var variants = await _productVariantRepository.GetAllSizeByProductColor(productId, colorL);
        if (variants.Count == 0)
            return Result<List<ResponseGetAllSizeDto>>.NotFound("اللون غير موجود");

        var sizes = variants.Select(v => new ResponseGetAllSizeDto
        {
            ProductVariantId = v.ProductVariantId, // ← الواجهة بتبعتو للسلة كـ productSizeId
            Size = v.Size,
            IsFoundProduct = v.IsFoundProduct
        }).ToList();

        return Result<List<ResponseGetAllSizeDto>>.Success(sizes);

    }
}
