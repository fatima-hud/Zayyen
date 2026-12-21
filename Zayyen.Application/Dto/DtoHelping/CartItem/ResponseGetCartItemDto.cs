using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Dto.CartItem.Response
 {
    public class ResponseGetCartItemDto
     {
        public int CartItemId {
            get;
            set;
        }
        public int ProductVariantId {
            get;
            set;
        }
        public int StoreId {
            get;
            set;
        }
        public string StoreName {
            get;
            set;
        }
        public int ProductId {
            get;
            set;
        }
        public string ProductImage {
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
        public decimal ?PriceAfterDiscount {
            get;
            set;
        }
        public enSize ?Size {
            get;
            set;
        }
        public string Color {
            get;
            set;
        }
        public string ColorHexCode {
            get;
            set;
        }
    }
}
