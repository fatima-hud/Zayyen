using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.ExchangeRate
 {
    public class ResponseRateDto
     {
        public int Id {
            get;
            set;
        }
        public decimal UsdToSyp {
            get;
            set;
        }
        public DateTime CreatedAt {
            get;
            set;
        }
    }
}
