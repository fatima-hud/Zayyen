using Zayyen.Application.Dto.Complaint.Response;
using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IComplaintRepository : IGenericRepositoryAsync<Complaint>
    {
        Task<List<Complaint>> GetAllComplaintByAdminAsync(string adminId);
        Task<Complaint> GetComplaintAsync(string userId, string storeOwnerId);
        Task<List<ResponseGetComplaintByUserDto>> GetAllComplaintByUserAsync(string userId);
    }
}
