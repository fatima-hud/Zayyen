using Zayyen.Application.Dto.Complaint.Response;

namespace Zayyen.Application.Complaints.Queries.GetByStore;

public class GetStoreComplaintsQuery : IRequest<Result<List<ResponseGetComplaintByStoreDto>>>
{
    public int StoreId { get; set; }
}
