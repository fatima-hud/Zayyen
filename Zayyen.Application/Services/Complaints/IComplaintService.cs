using Zayyen.Application.Dto.Complaint.Request;
using Zayyen.Application.Dto.Complaint.Response;
using Zayyen.Core.DtoHelping.Complaint;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Complaints
 {
    public interface IComplaintService
     {
        Task <Result <ResponseAddComplaintDto >> AddAsync(string userId, RequestAddComplaintDto request, CancellationToken cancellationToken = default);
        Task <Result <List <ResponseGetComplaintByStoreDto >>> GetAllByStoreAsync(string storeOwnerId);
        Task <Result <List <ResponseGetComplaintByUserDto >>> GetAllByUserAsync(string userId);
    }
}
