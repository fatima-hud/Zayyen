using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Enums;

namespace Zayyen.Application.Products.Queries.Filter
{
    public class FilterProductsQuery : IRequest<Result<List<ResponseGetDiscountProductDto>>>
    {
        public decimal? minPrice { get; set; }
        public decimal? maxPrice { get; set; }
        public enType? Type { get; set; }
        public string? Color { get; set; }
        public enSize? Size { get; set; }
    }
}