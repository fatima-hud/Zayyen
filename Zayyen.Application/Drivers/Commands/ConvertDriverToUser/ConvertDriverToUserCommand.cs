namespace Zayyen.Application.Drivers.Commands.ConvertDriverToUser;

public class ConvertDriverToUserCommand : IRequest<Result<bool>>
{
    public string Email { get; set; } = string.Empty;
}
