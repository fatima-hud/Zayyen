using System;
using System.Collections.Generic;
using System.Text;
namespace Zayyen.Application.Dto.Product.Response
 {
    public class ResponseProductImageDto
     {
        public int Id {
            get;
            set;
        }
        public int ProductId {
            get;
            set;
        }
        public string Color {
            get;
            set;
        }
         = "";
        public string ColorHexCode {
            get;
            set;
        }
         = "";
        public string ImageUrl {
            get;
            set;
        }
         = "";
        public bool IsMain {
            get;
            set;
        }
        public int SortOrder {
            get;
            set;
        }
    }
}
