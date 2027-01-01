using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductImages.Queries.GetByProduct;

public class GetProductImagesQueryHandler : IRequestHandler<GetProductImagesQuery, Result<List<ResponseProductImageDto>>>
{
    private readonly IProductImageRepository _imageRepository;
    private readonly IProductRepository _productRepository;

    public GetProductImagesQueryHandler(
        IProductImageRepository imageRepository,
        IProductRepository productRepository)
    {
        _imageRepository = imageRepository;
        _productRepository = productRepository;
    }

    public async Task<Result<List<ResponseProductImageDto>>> Handle(GetProductImagesQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId,cancellationToken);
        if (product == null)
            return Result<List<ResponseProductImageDto>>.NotFound("المنتج غير موجود");

        var images = await _imageRepository.GetByProductAsync(request.ProductId);
        return Result<List<ResponseProductImageDto>>.Success(images.Select(Map).ToList());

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
}
