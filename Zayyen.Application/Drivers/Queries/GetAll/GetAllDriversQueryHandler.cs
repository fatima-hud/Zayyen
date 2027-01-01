using Zayyen.Application.Dto.Driver;

namespace Zayyen.Application.Drivers.Queries.GetAll;

public class GetAllDriversQueryHandler : IRequestHandler<GetAllDriversQuery, Result<List<ResponseDriverDto>>>
{
    private readonly UserManager<User> _userManager;

    public GetAllDriversQueryHandler(
        UserManager<User> userManager)
    {
        _userManager = userManager;
    }

    public async Task<Result<List<ResponseDriverDto>>> Handle(GetAllDriversQuery request, CancellationToken cancellationToken)
    {
        var users = await _userManager.GetUsersInRoleAsync("Driver");
        return Result<List<ResponseDriverDto>>.Success(users.Select(u => new ResponseDriverDto
        {
            Id = u.Id,
            FullName = $"{u.FirstName} {u.LastName}".Trim(),
            Email = u.Email,
            PhoneNumber = u.PhoneNumber
        }).ToList());
    }
}
