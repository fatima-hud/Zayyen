namespace Zayyen.Application.Drivers.Commands.ConvertUserToDriver;

public class ConvertUserToDriverCommand : IRequest<Result<bool>>
{
    public string Email { get; set; } = string.Empty;
}
