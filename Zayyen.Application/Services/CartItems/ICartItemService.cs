using Zayyen.Application.Dto.CartItem.Request;
using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Application.Dto.Request;
using Zayyen.Application.Dto.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.CartItems
 {
    public interface ICartItemService
     {
        Task <Result <ResponseCartItemDto >> AddAsync(string userId, RequestCartItemDto dto,CancellationToken cancellationToken=default);
        Task <Result <ResponseUpdateQuantityItemInCartDto >> UpdateAsync(string userId, int cartItemId, UpdateCartItemDto dto,CancellationToken cancellationToken=default);
        Task <Result > DeleteAsync(string userId, RequestDeleteItemsFromCartDto request,CancellationToken cancellation=default);
        Task <Result <ResponseGetInfoCartDto >> GetItemsFromCartIdAsync(string userId);
    }
}
