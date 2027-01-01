using System.Text.RegularExpressions;
using Zayyen.Core.Helping;
using Zayyen.Application.Dto.User;

namespace Zayyen.Application.Users.Commands.UpdateProfile;

public class UpdateProfileCommand : IRequest<Result<ResponseUserDto>>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? BirthDate { get; set; }
    public enGender? Gender { get; set; }
}
