using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IDocumentRepository : IGenericRepositoryAsync<Document>
    {
        Task<Document> GetStoreDocumentByNationalIdFrontImageAsync(int storeId);
        Task<Document> GetStoreDocumentByNationalIdBackImageAsync(int storeId);
        Task<Document> GetStoreDocumentByStoreLicenseImageAsync(int storeId);
    }
}
