using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface ICommentRepository : IGenericRepositoryAsync<Comment>
    {
        Task<List<Comment>> GetAllCommentByProduct(int productId, int pageNumber, int pageSize);
    }
}
