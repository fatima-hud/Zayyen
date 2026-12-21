using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Product.Request
 {
    public class FilterOptionsDto
     {
        public List <FilterOptionDto > Types {
            get;
            set;
        }
         = new();
        public List <FilterOptionDto > Sizes {
            get;
            set;
        }
         = new();
        public List <string > Colors {
            get;
            set;
        }
         = new();
    }
}
