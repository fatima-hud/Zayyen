using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
namespace Zayyen.Application.Dto.Product.Request
 {
    public class RequestAddProductImageDto
     {
        public string Color {
            get;
            set;
        }
         = "";
        public IFormFile Image {
            get;
            set;
        }
         = null !;
    }
}
