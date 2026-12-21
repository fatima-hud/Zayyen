using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Order.Request
 {
    public class RequestUpdateOrderStatusDto
     {
        public enOrderStatus status {
            get;
            set;
        }
        public string ?CancelReason {
            get;
            set;
        }
    }
}
