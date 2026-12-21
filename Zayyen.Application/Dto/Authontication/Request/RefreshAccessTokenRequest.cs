using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Authontication.Request
 {
    public class RefreshAccessTokenRequest
     {
        [Required]
        public string AccessToken { get; set; }
          
         public string RefreshToken { get; set; }
        
    }
}
