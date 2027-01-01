using Zayyen.Application.Dto.Product.Response;

public class SearchAdvancedQuery : IRequest<Result<List<ResponseGetDiscountProductDto>>>
{
    public string? Keyword { get; set; }
    public enType? Type { get; set; }
    public string? Color { get; set; }
    public enSize? Size { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }

}