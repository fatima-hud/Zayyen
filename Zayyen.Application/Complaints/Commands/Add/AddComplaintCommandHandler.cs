using Zayyen.Application.Dto.Complaint.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Complaints.Commands.Add;

public class AddComplaintCommandHandler : IRequestHandler<AddComplaintCommand, Result<ResponseAddComplaintDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public AddComplaintCommandHandler(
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

    public async Task<Result<ResponseAddComplaintDto>> Handle(AddComplaintCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseAddComplaintDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var customer = await _userManager.FindByIdAsync(userId);
        if (customer == null || customer.IsDeleted)
            return Result<ResponseAddComplaintDto>.NotFound("مستخدم غير موجود");

        if (customer.IsBanned)
        {
            return Result<ResponseAddComplaintDto>.BadRequest("مستخدم محظور");
        }

        if (await _userManager.IsInRoleAsync(customer, "Admin"))
        {
            return Result<ResponseAddComplaintDto>.BadRequest("لا يمكن لصاحب المتجر ارسال شكوى");
        }

        var store = await _storeRepository.GetByIdAsync(request.StoreId,cancellationToken);
        if (store == null)
            return Result<ResponseAddComplaintDto>.NotFound("متجر غير موجود");

        var complaint = await _complaintRepository.GetComplaintAsync(userId, store.OwnerId);
        if (complaint == null)
        {
            complaint = new Complaint
            {
                CustomerId = userId,
                StoreOwnerId = store.OwnerId,
                Description = request.Description,
                Title = request.Title,
                CreatedAt = DateTime.UtcNow
            };
            await _complaintRepository.AddAsync(complaint,cancellationToken);
        }

        var response = new ResponseAddComplaintDto
        {
            Id = complaint.Id,
            CustomerId = complaint.CustomerId,
            Title = complaint.Title,
            StoreOwnerId = complaint.StoreOwnerId,
            StoreName = store.StoreName,
            StoreLogoUrl = store.Logo,
            CustomerFullName = customer.FullName,
            CustomerImageUrl = customer.ProfilePhoto,
            Description = complaint.Description,
            CreatedAt = complaint.CreatedAt,
        };

        return Result<ResponseAddComplaintDto>.Success(response);

    }
}
