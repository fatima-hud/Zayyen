using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetAllSuggestClothingItemsByProductIdQuery;

public sealed class GetAllSuggestClothingItemsByProductIdQueryHandler : IRequestHandler<GetAllSuggestClothingItemsByProductIdQuery, Result<List<ResponseSuggestProductDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;

    public GetAllSuggestClothingItemsByProductIdQueryHandler(
        IProductRepository productRepository,
        IProductImageRepository productImageRepository)
    {
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
    }

    public async Task<Result<List<ResponseSuggestProductDto>>> Handle(GetAllSuggestClothingItemsByProductIdQuery request, CancellationToken cancellationToken)
    {
       

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);
        if (product == null)
            return Result<List<ResponseSuggestProductDto>>.NotFound("المنتج غير موجود");

        var sug = await _productImageRepository.GetAllSuggestClothingItemsByProductId(request.ProductId);
        if (sug == null)
            return Result<List<ResponseSuggestProductDto>>.NotFound("لا يوجد اي اقتراحات للمنتج");

        return Result<List<ResponseSuggestProductDto>>.Success(sug);

    }
}
