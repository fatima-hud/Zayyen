using Zayyen.Application.Dto.Authontication.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.LogIn.Response
 {
    public class LogInResponse
     {
        public List <GetRolesDto > GetRoles { get; set; } = new List<GetRolesDto>();
        public JwtAuthResult JwtAuthResult { get; set; } = new JwtAuthResult();

    }
}
