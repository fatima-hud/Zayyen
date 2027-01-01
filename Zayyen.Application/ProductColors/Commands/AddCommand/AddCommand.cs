using Microsoft.AspNetCore.Http;
using Zayyen.Application.Dto.Response;

namespace Zayyen.Application.ProductColors.Commands.AddCommand;

public sealed record AddCommand() : IRequest<Result<ResponseClothingItemDto>>
{
 
    public int productId { get; set; }
    public string Color { get; set; } = string.Empty;
    public string ColorHexCode { get; set; } = string.Empty;
    public IFormFile Image { get; set; } = null!;


}


