using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface ICategoryRepository : IGenericRepositoryAsync<Category>
    {
        Task<bool> IsCategoryFound(string Name);
    }
}
