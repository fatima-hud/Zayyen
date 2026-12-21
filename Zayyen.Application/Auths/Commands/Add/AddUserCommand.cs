using MediatR;
using Zayyen.Core.Results;

namespace Zayyen.Application.Auths.Commands.Add
{
    public class AddUserCommand : IRequest<Result>
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public enGender Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Password { get; set; } = string.Empty;
    }
}