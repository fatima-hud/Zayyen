using Zayyen.Application.Dto.Complaint.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Complaints.Queries.GetByStore;

public class GetStoreComplaintsQueryHandler : IRequestHandler<GetStoreComplaintsQuery, Result<List<ResponseGetComplaintByStoreDto>>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetStoreComplaintsQueryHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        IComplaintRepository complaintRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _complaintRepository = complaintRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetComplaintByStoreDto>>> Handle(GetStoreComplaintsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetComplaintByStoreDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var owner = await _userManager.FindByIdAsync(userId);
        if (owner == null || owner.IsDeleted)
        {
            return Result<List<ResponseGetComplaintByStoreDto>>.NotFound("صاحب متجر غير موجود");
        }

        if (owner.IsBanned)
        {
            return Result<List<ResponseGetComplaintByStoreDto>>.BadRequest("مستخدم محظور");
        }

        var storeOwner = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
        if (storeOwner == null)
        {
            return Result<List<ResponseGetComplaintByStoreDto>>.NotFound("المستخدم ليس لديه متجر بعد");
        }

        var complaints = await _complaintRepository.GetAllComplaintByAdminAsync(userId);
        var response = complaints.Select(c => new ResponseGetComplaintByStoreDto
        {
            ComplaintId = c.Id,
            CustomerId = c.CustomerId,
            Title = c.Title,
            CustomerFullName = c.Customer.FullName,
            CustomerImageUrl = c.Customer.ProfilePhoto,
            Description = c.Description,
            CreatedAt = c.CreatedAt,
            NumberOfUnReadMessage = c.Messages.Count(m => !m.IsRead && m.SenderId == c.CustomerId),
        }).ToList();

        return Result<List<ResponseGetComplaintByStoreDto>>.Success(response);

    }
}
