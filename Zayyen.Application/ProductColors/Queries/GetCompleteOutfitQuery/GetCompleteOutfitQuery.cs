using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Application.Dto.ProductColor.Response;
using Zayyen.Application.Dto.Response;
using Zayyen.Core.Results;
using MediatR;
using Zayyen.Application.Dto.ClothingItem.Request;

namespace Zayyen.Application.ProductColors.Queries.GetCompleteOutfitQuery;

public sealed record GetCompleteOutfitQuery(RequestCompleteOutfitDto request) : IRequest<Result<List<ResponseSuggestProductDto>>>;
