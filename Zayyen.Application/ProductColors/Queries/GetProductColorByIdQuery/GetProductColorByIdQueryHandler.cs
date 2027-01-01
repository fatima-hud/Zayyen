using Zayyen.Application.Dto.ProductColor.Response;

namespace Zayyen.Application.ProductColors.Queries.GetProductColorByIdQuery;

public sealed class GetProductColorByIdQueryHandler : IRequestHandler<GetProductColorByIdQuery, Result<ResponseGetProductColorDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;

    public GetProductColorByIdQueryHandler(
        IProductRepository productRepository,
        IProductImageRepository productImageRepository)
    {
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
    }

    public async Task<Result<ResponseGetProductColorDto>> Handle(GetProductColorByIdQuery command, CancellationToken cancellationToken)
    {
        var productColorId = command.productColorId;

        var image = await _productImageRepository.GetByIdAsync(productColorId, cancellationToken);
        if (image == null)
            return Result<ResponseGetProductColorDto>.NotFound("العنصر غير موجود");

        var product = await _productRepository.GetByIdAsync(image.ProductId, cancellationToken);
        if (product == null)
            return Result<ResponseGetProductColorDto>.NotFound("المنتج غير موجود");

        return Result<ResponseGetProductColorDto>.Success(new ResponseGetProductColorDto
        {
            Id = image.Id,
            Color = image.Color,
            Image = image.ImageUrl
        });

    }
}
