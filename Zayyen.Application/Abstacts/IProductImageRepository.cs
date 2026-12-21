using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Core.DtoHelping.ClothingItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
 {
    public interface IProductImageRepository : IGenericRepositoryAsync <ProductImage >
     {
        Task <bool > IsProductHasColorAsync(int productId, string color);
        //صورأوvariantsغيرمحذوفة
        Task <ProductImage ? > GetWithProductAsync(int id);
        //Include(Product)
        Task <List <ProductImage >> GetByProductAsync(int productId);
        //!IsDeleted
        Task <List <ProductImage >> GetByColorAsync(int productId, string color);
        //tracked(للتعديل)
        Task <List <ResponseSuggestProductDto >> GetAllSuggestClothingItemsByProductId(int productId, int ?colorId = null, int perSlot = 4);
    }
}
