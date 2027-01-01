using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetAllClothingItemByProductQuery;

public sealed record GetAllClothingItemByProductQuery(int productId) : IRequest<Result<List<ResponseGetClothingItemDto>>>;
