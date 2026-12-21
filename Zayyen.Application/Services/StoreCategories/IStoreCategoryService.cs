using Zayyen.Application.Dto.StoreCategory.Request;
using Zayyen.Application.Dto.StoreCategory.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.StoreCategories
 {
    public interface IStoreCategoryService
     {
        Task <Result <ResponseGetStoreCategoryDto >> AddAsync(string userId, RequestAddStoreCategoryDto dto, CancellationToken cancellationToken = default);
        Task <Result > DeleteAsync(string userId, int storeCategoryId, CancellationToken cancellationToken = default);
        Task <Result <List <ResponseGetStoreCategoryDto >>> GetAllStoreCategoryAsync(string userId);
        Task <Result <List <ResponseGetStoreCategoryDto >>> GetAllStoreCategoryAsync(int storeId);
    }
}
