using Zayyen.Application.Dto.Product.Response;

public class GetProductQueryHandler:IRequestHandler<GetProductQuery, Result<ResponseProductDetailsDto>>    
{
    private readonly IProductRepository _productRepository;
    private readonly IProductVariantRepository _productVariantRepository;

    public GetProductQueryHandler(
        IProductRepository productRepository,
        IProductVariantRepository productVariantRepository)
    {
        _productRepository = productRepository;
        _productVariantRepository = productVariantRepository;
    }

    public async Task<Result<ResponseProductDetailsDto>> Handle( GetProductQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
           

        if (product == null)
            return Result<ResponseProductDetailsDto>.NotFound("منتج غير موجود");

        var colors = await _productVariantRepository.GetAllColorByProduct(request.ProductId, cancellationToken);


        var sizes = await _productVariantRepository
            .GetAllSizeByProduct(request.ProductId, cancellationToken);

        var rating = await _productRepository.GetRatingAsync(request.ProductId, cancellationToken);
        var res = new ResponseProductDetailsDto
        {
            Id = product.Id,
            Description = product.Description,
            StoreId = product.StoreId,
            StoreName = product.Store.StoreName,
            CategoryId = product.CategoryId,
            Price = product.Price,
            Rating = rating,
            Image = product.Image,
            Name = product.Name,
            DiscountPercentage = product.DiscountPercentage,
            DiscountStartDate = product.DiscountStartDate,
            DiscountEndDate = product.DiscountEndDate,
            PriceAfterDiscount = product.PriceAfterDiscount,
            Colors = colors,
            Sizes = sizes
        };

        return Result<ResponseProductDetailsDto>.Success(res);
    }
}