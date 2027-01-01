
namespace Zayyen.Application.Carts.Commands.DeleteItems;

public class DeleteCartItemsCommand : IRequest<Result>
{
    public List<int> CartItemIds { get; set; } = new();
}
