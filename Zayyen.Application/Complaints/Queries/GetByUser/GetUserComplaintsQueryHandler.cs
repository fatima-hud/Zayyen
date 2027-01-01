using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Dto.Complaint.Response;

namespace Zayyen.Application.Complaints.Queries.GetByUser;

public class GetUserComplaintsQueryHandler : IRequestHandler<GetUserComplaintsQuery, Result<List<ResponseGetComplaintByUserDto>>>
{
    private readonly UserManager<User> _userManager;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetUserComplaintsQueryHandler(
        UserManager<User> userManager,
        IComplaintRepository complaintRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _complaintRepository = complaintRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetComplaintByUserDto>>> Handle(GetUserComplaintsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetComplaintByUserDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<List<ResponseGetComplaintByUserDto>>.NotFound("صاحب متجر غير موجود");
        }

        if (user.IsBanned)
        {
            return Result<List<ResponseGetComplaintByUserDto>>.BadRequest("مستخدم محظور");
        }

        var complaints = await _complaintRepository.GetAllComplaintByUserAsync(userId);
        return Result<List<ResponseGetComplaintByUserDto>>.Success(complaints);

    }
}
