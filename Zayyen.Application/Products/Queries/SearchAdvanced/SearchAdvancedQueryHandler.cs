using Zayyen.Application.Dto.Product.Response;

public class SearchAdvancedQueryHandler
    : IRequestHandler<SearchAdvancedQuery, Result<List<ResponseGetDiscountProductDto>>>
{
    private readonly IProductRepository _productRepository;

    public SearchAdvancedQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<List<ResponseGetDiscountProductDto>>> Handle( SearchAdvancedQuery request, CancellationToken cancellationToken)

    {
        var products = await _productRepository.SearchAdvancedAsync(request.Keyword, request.Type, request.Color, request.Size, request.MinPrice, request.MaxPrice, cancellationToken);
        return Result<List<ResponseGetDiscountProductDto>>.Success(products ?? new List<ResponseGetDiscountProductDto>(), "Success");
    }
}