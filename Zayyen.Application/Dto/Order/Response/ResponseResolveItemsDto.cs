using System;
using System.Collections.Generic;
using System.Text;
namespace Zayyen.Application.Dto.Order.Response
 {
    public class ResponseResolveItemsDto
     {
        public int OrderId {
            get;
            set;
        }
        public decimal KeptTotal {
            get;
            set;
        }
        public decimal DeliveryFee {
            get;
            set;
        }
        public decimal FinalTotal {
            get;
            set;
        }
        public bool AllReturned {
            get;
            set;
        }
    }
}
