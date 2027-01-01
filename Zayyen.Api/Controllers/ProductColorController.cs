using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.ClothingItem.Request;
using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Application.Dto.ProductColor.Response;
using Zayyen.Application.Dto.Response;
using Zayyen.Application.ProductColors.Commands.AddCommand;
using Zayyen.Application.ProductColors.Commands.DeleteProductColorCommand;
using Zayyen.Application.ProductColors.Commands.UpdateCommand;
using Zayyen.Application.ProductColors.Queries.GetAllClothingItemByProductQuery;
using Zayyen.Application.ProductColors.Queries.GetAllProductInventoryAlertQuery;
using Zayyen.Application.ProductColors.Queries.GetAllSizeByProductColorQuery;
using Zayyen.Application.ProductColors.Queries.GetAllSuggestClothingItemsByProductIdQuery;
using Zayyen.Application.ProductColors.Queries.GetCompleteOutfitQuery;
using Zayyen.Application.ProductColors.Queries.GetProductColorByIdQuery;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductColorController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<ResponseGetProductColorDto>> GetById([FromQuery] int productColorId, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetProductColorByIdQuery(productColorId), cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetProductColorDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetClothingItemDto>>> GetAllByProduct([FromQuery] int productId, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllClothingItemByProductQuery(productId), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetClothingItemDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetAllSizeDto>>> GetAllSizes([FromQuery] int productId, [FromQuery] string color, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllSizeByProductColorQuery(productId, color), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetAllSizeDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseSuggestProductDto>>> GetSuggestions([FromBody] GetAllSuggestClothingItemsByProductIdQuery dto, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(dto, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseSuggestProductDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseSuggestProductDto>>> GetCompleteOutfit([FromBody] RequestCompleteOutfitDto dto, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetCompleteOutfitQuery(dto), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseSuggestProductDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<List<ResponseInventoryAlertDto>>> GetInventoryAlerts([FromQuery] int storeId, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllProductInventoryAlertQuery(User.FindFirstValue(ClaimTypes.NameIdentifier)!, storeId), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseInventoryAlertDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseClothingItemDto>> Add([FromForm] AddCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseClothingItemDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseClothingItemDto>> Update( [FromForm] UpdateCommand dto, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(dto, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseClothingItemDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> Delete([FromQuery] DeleteProductColorCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
