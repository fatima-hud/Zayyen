using Zayyen.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Core.DtoHelping.ClothingItem.Response
 {
    public class ResponseSuggestProductDto
     {
        public int ProductId {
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
        public string ColorHexCode {
            get;
            set;
        }
        public string ImageUrl {
            get;
            set;
        }
        public string ?Name {
            get;
            set;
        }
        public string Color {
            get;
            set;
        }
        public enGender Gender {
            get;
            set;
        }
        public enSeason Season {
            get;
            set;
        }
        public enOccasion Occasion {
            get;
            set;
        }
        public enType Type {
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
        public double ?RatingValue {
            get;
            set;
        }
        public string Slot {
            get;
            set;
        }
         = string.Empty;
    }
}
