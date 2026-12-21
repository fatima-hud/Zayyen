using Zayyen.Application.Dto.ClothingItem.Request;
using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Application.Dto.ProductColor.Response;
using Zayyen.Application.Dto.Response;
using Zayyen.Core.DtoHelping.ClothingItem;
using Zayyen.Core.DtoHelping.ClothingItem.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.ProductColors
 {
    public interface IProductColorService
     {
        Task <Result <ResponseClothingItemDto >> AddAsync(string UserId, int productId, RequestAddClothingItemDto request, CancellationToken cancellationToken = default);
        Task <Result <ResponseClothingItemDto >> UpdateAsync(string UserId, int clothItemId, RequestUpdateClothingItemDto request);
        Task <Result <List <ResponseSuggestProductDto >>> GetAllSuggestClothingItemsByProductIdAsync(RequestSuggestProductDto request);
        Task <Result <List <ResponseGetClothingItemDto >>> GetAllClothingItemByProduct(int productId);
        Task <Result <ResponseGetProductColorDto >> GetProductColorById(int productColorId);
        Task <Result <List <ResponseGetAllSizeDto >>> GetAllSizeByProductColorAsync(int productId, string color);
        Task <Result <List <ResponseInventoryAlertDto >>> GetAllProductInventoryAlertAsync(string userId);
        Task <Result > DeleteProductColor(string userId, int productColorId);
        Task <Result <List <ResponseSuggestProductDto >>> GetCompleteOutfitAsync(RequestCompleteOutfitDto request);
    }
}
