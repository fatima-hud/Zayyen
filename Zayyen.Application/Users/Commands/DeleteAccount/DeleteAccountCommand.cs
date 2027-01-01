
namespace Zayyen.Application.Users.Commands.DeleteAccount;

public class DeleteAccountCommand : IRequest<Result>
{
    public string UserId { get; set; } = null!;
}
