using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Order.Request
 {
    public class OrderItemDto
     {
        public int ProductId {
            get;
            set;
        }
        public int Quantity {
            get;
            set;
        }
        public enSize Size {
            get;
            set;
        }
        public string Color {
            get;
            set;
        }
    }
}
