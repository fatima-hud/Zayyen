using System;
using System.Collections.Generic;
using System.Text;
namespace Zayyen.Application.Dto.Order.Request
 {
    public class RequestResolveItemsDto
     {
        public int OrderId {
            get;
            set;
        }
        public List <ItemDecisionDto > Items {
            get;
            set;
        }
         = new();
    }
    public class ItemDecisionDto
     {
        public int OrderItemId {
            get;
            set;
        }
        public bool Keep {
            get;
            set;
        }
    }
}
