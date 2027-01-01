using Zayyen.Application.Dto.ProductColor.Response;

namespace Zayyen.Application.ProductColors.Queries.GetProductColorByIdQuery;

public sealed record GetProductColorByIdQuery(int productColorId) : IRequest<Result<ResponseGetProductColorDto>>;
