using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.Order.Response
 {
    public class ResponseGetOrderDto
     {
        public int Id {
            get;
            set;
        }
        public string Address {
            get;
            set;
        }
        public decimal TotalPrice {
            get;
            set;
        }
        public DateTime CreatedAt {
            get;
            set;
        }
        public enOrderStatus Status {
            get;
            set;
        }
        public decimal DeliveryFee {
            get;
            set;
        }
        public decimal ?FinalTotal {
            get;
            set;
        }
        public bool AllReturned {
            get;
            set;
        }
        public DateTime ?DeliveredAt {
            get;
            set;
        }
        public string ?CustomerName {
            get;
            set;
        }
        public string ?CustomerPhone {
            get;
            set;
        }
        public int ItemsCount {
            get;
            set;
        }
        public List <string > StoreNames {
            get;
            set;
        }
         = new();
    }
}
