using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.Role.Request
{
    public class RequestAddRoleDto
    {
        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        public string RoleName { get; set; } = string.Empty;
    }
}