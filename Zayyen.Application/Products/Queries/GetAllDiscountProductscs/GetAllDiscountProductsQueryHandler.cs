using Zayyen.Application.Dto.Product.Response;

public class GetAllDiscountProductsQueryHandler
    : IRequestHandler<GetAllDiscountProductsQuery, Result<List<ResponseGetDiscountProductDto>>>
{
    private readonly IProductRepository _productRepository;

    public GetAllDiscountProductsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<List<ResponseGetDiscountProductDto>>> Handle(GetAllDiscountProductsQuery request, CancellationToken cancellationToken)
    {
        var products = await _productRepository.GetAllDiscountProductsAsync(cancellationToken);
        var res = products.Select(x => new ResponseGetDiscountProductDto
        {
            Id = x.Id,
            StoreId = x.StoreId,
            StoreName = x.Store.StoreName,
            Name = x.Name,
            Price = x.Price,
            PriceAfterDiscount = x.PriceAfterDiscount,
            DiscountPercentage = x.DiscountPercentage,
            DiscountStartDate = x.DiscountStartDate,
            DiscountEndDate = x.DiscountEndDate,
            Image = x.Image
        }).ToList();

        return Result<List<ResponseGetDiscountProductDto>>.Success(res);
    }
}