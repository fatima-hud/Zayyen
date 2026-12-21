using Zayyen.Application.Dto.Category.Request;
using Zayyen.Application.Dto.Category.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Categories
 {
    public interface ICategoryService
     {
        Task <Result <ResponseCategory >> AddAsync(RequestAddCategory request, CancellationToken cancellationToken);
        Task <Result > SoftDeleteAsync(int categoryId, CancellationToken cancellationToken);
        Task <Result <List <ResponseCategory >>> GetAllCategoryAsync();
    }
}
