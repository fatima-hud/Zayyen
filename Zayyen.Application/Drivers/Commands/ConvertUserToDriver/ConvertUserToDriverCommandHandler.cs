namespace Zayyen.Application.Drivers.Commands.ConvertUserToDriver;

public class ConvertUserToDriverCommandHandler : IRequestHandler<ConvertUserToDriverCommand, Result<bool>>
{
    private readonly UserManager<User> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IOrderRepository _orderRepository;

    public ConvertUserToDriverCommandHandler(
        UserManager<User> userManager,
        RoleManager<IdentityRole> roleManager,
        IOrderRepository orderRepository)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _orderRepository = orderRepository;
    }

    public async Task<Result<bool>> Handle(ConvertUserToDriverCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) return Result<bool>.NotFound("المستخدم غير موجود");
        if(user.IsBanned)return Result<bool>.BadRequest("المستخدم محظور");
        var roles = await _userManager.GetRolesAsync(user);
        if (roles.Contains("SuperAdmin")) return Result<bool>.BadRequest("لا يمكن تحويل حساب أدمن");
        if (roles.Contains("Driver")) return Result<bool>.BadRequest("المستخدم سائق مسبقاً");
        if (roles.Contains("Admin")) return Result<bool>.BadRequest("المستخدم صاحب متجر");

        var hasActive = await _orderRepository.HasActiveOrderAsync(user.Id);
        if (hasActive) return Result<bool>.BadRequest("المستخدم عنده طلبات شغّالة كزبون");

        if (!await _roleManager.RoleExistsAsync("Driver"))
            await _roleManager.CreateAsync(new IdentityRole("Driver"));

        var remove = await _userManager.RemoveFromRolesAsync(user, roles);
        if (!remove.Succeeded) return Result<bool>.BadRequest("فشل إزالة الأدوار الحالية");

        var add = await _userManager.AddToRoleAsync(user, "Driver");
        if (!add.Succeeded)
        {
            // تراجع
            await _userManager.AddToRolesAsync(user, roles);
            return Result<bool>.BadRequest("فشل إسناد دور السائق");
        }

        await _userManager.UpdateSecurityStampAsync(user);
        return Result<bool>.Success(true);
    }
}
