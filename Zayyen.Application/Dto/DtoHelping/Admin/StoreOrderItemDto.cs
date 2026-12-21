using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.DtoHelping.Admin
 {
    public class StoreOrderItemDto
     {
        public int ProductId {
            get;
            set;
        }
        public string ?ProductName {
            get;
            set;
        }
        public string ?Image {
            get;
            set;
        }
        public string ?Color {
            get;
            set;
        }
        public string ?ColorHexCode {
            get;
            set;
        }
        public string ?Size {
            get;
            set;
        }
        public int Quantity {
            get;
            set;
        }
        public decimal Price {
            get;
            set;
        }
        //سعرالوحدةبالليرةوقتالطلب
        public decimal LineTotal {
            get;
            set;
        }
        //Price*Quantity
        public ItemFulfillmentStatus FulfillmentStatus {
            get;
            set;
        }
    }
    public class StoreOrderDto
     {
        public int Id {
            get;
            set;
        }
        public string Status {
            get;
            set;
        }
         = "";
        public DateTime CreatedAt {
            get;
            set;
        }
        public bool IsPickup {
            get;
            set;
        }
        public decimal TotalPrice {
            get;
            set;
        }
        //مجموعقطعهالمتجرفقط
        public List <StoreOrderItemDto > Items {
            get;
            set;
        }
         = new();
    }
    public class StoreOrdersSummaryDto
     {
        public int OrdersCount {
            get;
            set;
        }
        //بدونالملغية
        public decimal TotalSales {
            get;
            set;
        }
        //بدونالملغية
        public decimal AverageOrder {
            get;
            set;
        }
        //بدونالملغية
        public int ReturnedCount {
            get;
            set;
        }
    }
    public class ResponseStoreOrdersDto
     {
        public List <StoreOrderDto > Processing {
            get;
            set;
        }
         = new();
        public List <StoreOrderDto > OutOfDelivery {
            get;
            set;
        }
         = new();
        public List <StoreOrderDto > Delivered {
            get;
            set;
        }
         = new();
        public List <StoreOrderDto > Cancelled {
            get;
            set;
        }
         = new();
        public StoreOrdersSummaryDto Summary {
            get;
            set;
        }
         = new();
        public List <StoreOrderDto > Returned {
            get;
            set;
        }
         = new();
    }
    public class StoreOrderRow
     {
        public int OrderId {
            get;
            set;
        }
        public enOrderStatus Status {
            get;
            set;
        }
        public DateTime CreatedAt {
            get;
            set;
        }
        public bool IsPickup {
            get;
            set;
        }
        public int ProductId {
            get;
            set;
        }
        public string ?ProductName {
            get;
            set;
        }
        public string ?Image {
            get;
            set;
        }
        public string ?Color {
            get;
            set;
        }
        public string ?ColorHexCode {
            get;
            set;
        }
        public string ?Size {
            get;
            set;
        }
        public int Quantity {
            get;
            set;
        }
        public decimal Price {
            get;
            set;
        }
        public ItemFulfillmentStatus FulfillmentStatus {
            get;
            set;
        }
    }
}
