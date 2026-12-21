using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IMessageRepository : IGenericRepositoryAsync<Message>
    {
        Task<bool> IsMessageFoundByComplaintAsync(int complaintId, int messageId);
        Task<int> MarkAsReadAsync(string userId, int complaintId);
        Task<List<Message>> GetAllMessageByComplaintIdAsync(int complaintId);
    }
}
