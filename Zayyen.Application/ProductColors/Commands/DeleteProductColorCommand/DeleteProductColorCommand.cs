using System.Reflection.Emit;

namespace Zayyen.Application.ProductColors.Commands.DeleteProductColorCommand;

public sealed record DeleteProductColorCommand(): IRequest<Result>
{
    public int ProductImageId { get; set; }
    public int StoreId { get; set; }
}
