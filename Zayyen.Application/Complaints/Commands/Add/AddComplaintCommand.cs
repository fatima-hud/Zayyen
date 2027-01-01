using Zayyen.Application.Dto.Complaint.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Complaints.Commands.Add;

public class AddComplaintCommand : IRequest<Result<ResponseAddComplaintDto>>
{
    public int StoreId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
}
