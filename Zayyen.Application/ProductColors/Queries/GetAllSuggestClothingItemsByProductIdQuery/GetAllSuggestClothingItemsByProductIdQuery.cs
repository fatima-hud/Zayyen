using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetAllSuggestClothingItemsByProductIdQuery;

public sealed record GetAllSuggestClothingItemsByProductIdQuery : IRequest<Result<List<ResponseSuggestProductDto>>>
{
    public int ProductId { get; set; }
}
