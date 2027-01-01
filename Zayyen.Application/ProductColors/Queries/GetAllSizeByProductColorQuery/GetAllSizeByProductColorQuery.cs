using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.ProductColors.Queries.GetAllSizeByProductColorQuery;

public sealed record GetAllSizeByProductColorQuery(int productId, string color) : IRequest<Result<List<ResponseGetAllSizeDto>>>;
