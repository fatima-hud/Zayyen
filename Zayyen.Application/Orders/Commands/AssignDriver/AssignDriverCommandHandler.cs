namespace Zayyen.Application.Orders.Commands.AssignDriver;

public class AssignDriverCommandHandler : IRequestHandler<AssignDriverCommand, Result<bool>>
{
    private readonly UserManager<User> _userManager;
    private readonly IOrderRepository _orderRepository;

    public AssignDriverCommandHandler(
        UserManager<User> userManager,
        IOrderRepository orderRepository)
    {
        _userManager = userManager;
        _orderRepository = orderRepository;
    }

    public async Task<Result<bool>> Handle(AssignDriverCommand request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByIdAsync(request.DriverId);
        if (user == null || !await _userManager.IsInRoleAsync(user, "Driver"))
            return Result<bool>.BadRequest("المستخدم ليس سائقاً");

        var order = await _orderRepository.GetByIdAsync(request.OrderId, cancellationToken);
        if (order == null) return Result<bool>.NotFound("الطلب غير موجود");

        order.DriverId = request.DriverId;
        await _orderRepository.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}
