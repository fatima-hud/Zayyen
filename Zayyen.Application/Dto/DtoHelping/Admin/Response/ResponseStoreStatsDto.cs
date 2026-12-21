using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.DtoHelping.Admin.Response
 {
    public class ResponseStoreStatsDto
     {
        public decimal TotalSales {
            get;
            set;
        }
        //مبيعاتالطلباتالمسلّمة(كلالوقت)
        public int OrdersCount {
            get;
            set;
        }
        //عددالطلباتيليفيهامنتجاتمنالمتجر
        public int ProcessingCount {
            get;
            set;
        }
        //منهاقيدالتنفيذ
        public decimal AvgOrderValue {
            get;
            set;
        }
        //متوسطقيمةالطلبالمسلّم
        public List <SalesPerDayDto > SalesPerDay {
            get;
            set;
        }
         = new();
        public List <OrdersByStatusDto > OrdersByStatus {
            get;
            set;
        }
         = new();
        public List <TopProductDto > TopProducts {
            get;
            set;
        }
         = new();
    }
    public class SalesPerDayDto
     {
        public string Date {
            get;
            set;
        }
         = string.Empty;
        //مثلاً21/11
        public decimal Total {
            get;
            set;
        }
    }
    public class OrdersByStatusDto
     {
        public string Status {
            get;
            set;
        }
         = string.Empty;
        //Processing/OutOfDelivery/Delivered/Cancelled
        public int Count {
            get;
            set;
        }
    }
    public class TopProductDto
     {
        public int ProductId {
            get;
            set;
        }
        public string Name {
            get;
            set;
        }
         = string.Empty;
        public int Quantity {
            get;
            set;
        }
        public string ?Image {
            get;
            set;
        }
    }
}
