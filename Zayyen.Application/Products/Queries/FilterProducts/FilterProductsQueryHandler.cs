using Zayyen.Application.Dto.Product.Response;

namespace Zayyen.Application.Products.Queries.Filter
{
    public class FilterProductsQueryHandler : IRequestHandler<FilterProductsQuery, Result<List<ResponseGetDiscountProductDto>>>
    {
        private readonly IProductRepository _productRepository;

        public FilterProductsQueryHandler(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<Result<List<ResponseGetDiscountProductDto>>> Handle(FilterProductsQuery request, CancellationToken cancellationToken)
        {
            var products = await _productRepository.FilterAsync( request.Type,request.Color,  request.Size, request.minPrice, request.maxPrice,cancellationToken);

            var res = new List<ResponseGetDiscountProductDto>();

            if (products == null || products.Count == 0)
            {
                return Result<List<ResponseGetDiscountProductDto>>.Success(res);
            }

            return Result<List<ResponseGetDiscountProductDto>>.Success(products, "Success");
        }
    }
}