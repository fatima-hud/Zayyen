namespace Zayyen.Application.Drivers.Commands.ConvertDriverToUser;

public class ConvertDriverToUserCommandHandler : IRequestHandler<ConvertDriverToUserCommand, Result<bool>>
{
    private readonly UserManager<User> _userManager;
    private readonly IOrderRepository _orderRepository;

    public ConvertDriverToUserCommandHandler(
        UserManager<User> userManager,
        IOrderRepository orderRepository)
    {
        _userManager = userManager;
        _orderRepository = orderRepository;
    }

    public async Task<Result<bool>> Handle(ConvertDriverToUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) return Result<bool>.NotFound("المستخدم غير موجود");
        if (!await _userManager.IsInRoleAsync(user, "Driver"))
            return Result<bool>.BadRequest("المستخدم ليس سائقاً");

        var hasActive = await _orderRepository.HasActiveDeliveryOrderAsync(user.Id);
        if (hasActive) return Result<bool>.BadRequest("السائق عنده طلبات غير مكتملة");

        var remove = await _userManager.RemoveFromRoleAsync(user, "Driver");
        if (!remove.Succeeded) return Result<bool>.BadRequest("فشل إزالة دور السائق");

        // ⚠️ اسم دور الزبون عندك
        var add = await _userManager.AddToRoleAsync(user, "User");
        if (!add.Succeeded)
        {
            // تراجع
            await _userManager.AddToRoleAsync(user, "Driver");
            return Result<bool>.BadRequest("فشل إسناد دور المستخدم");
        }

        await _userManager.UpdateSecurityStampAsync(user);
        return Result<bool>.Success(true);
    }
}
