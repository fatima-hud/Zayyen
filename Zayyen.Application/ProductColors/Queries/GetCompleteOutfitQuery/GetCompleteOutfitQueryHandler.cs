using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetCompleteOutfitQuery;

public sealed class GetCompleteOutfitQueryHandler : IRequestHandler<GetCompleteOutfitQuery, Result<List<ResponseSuggestProductDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;

    public GetCompleteOutfitQueryHandler(
        IProductRepository productRepository,
        IProductImageRepository productImageRepository)
    {
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
    }

    public async Task<Result<List<ResponseSuggestProductDto>>> Handle(GetCompleteOutfitQuery command, CancellationToken cancellationToken)
    {
        var request = command.request;

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result<List<ResponseSuggestProductDto>>.NotFound("المنتج غير موجود");

       
        var outfit = await _productImageRepository.GetAllSuggestClothingItemsByProductId(request.ProductId, request.ColorId);
        return Result<List<ResponseSuggestProductDto>>.Success(outfit ?? new List<ResponseSuggestProductDto>());

    }
}
