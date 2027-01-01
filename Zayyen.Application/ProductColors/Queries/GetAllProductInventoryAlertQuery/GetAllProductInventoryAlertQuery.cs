using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Core.Results;
using MediatR;

namespace Zayyen.Application.ProductColors.Queries.GetAllProductInventoryAlertQuery;

public sealed record GetAllProductInventoryAlertQuery(string userId, int storeId)
    : IRequest<Result<List<ResponseInventoryAlertDto>>>;