using Zayyen.Application.Dto.Role.Response;

namespace Zayyen.Application.Dto.User
{
    public class ResponseGetActiveUserDto
    {
        public string Id { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string ProfilePhoto { get; set; } = string.Empty;

        public DateTime BirthDate { get; set; }

        public enGender Gender { get; set; }

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public List<ResponseGetRolesByUserDto> Roles { get; set; } = new();
    }
}