using Zayyen.Application.Dto.Complaint.Response;

namespace Zayyen.Application.Complaints.Queries.GetByUser;

public class GetUserComplaintsQuery : IRequest<Result<List<ResponseGetComplaintByUserDto>>>
{
}
