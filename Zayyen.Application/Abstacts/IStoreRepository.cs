using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
 {
    public interface IStoreRepository : IGenericRepositoryAsync <Store >
     {
        Task <bool > IsNameExistAsync(string name);
        Task <bool > IsNameExistAsync(string name, int storeId);
        Task <bool > IsUserExistByIdAndStatueApprovedAsync(string userId);
        Task <bool > IsUserHasPendingStoreAsync(string userId);
        Task <List <Store >> GetAllPendingStoreAsync();
        Task <List <Store >> GetAllActiveStoreAsync();
        Task <Store > GetStoreByAdminAsync(string ownerId);
        Task <List <Store >> GetAllRequestStoresByUserAsync(string userId);
        Task <List <Store >> GetAllRequestStoreByFilter(enStoreStatus storeStatus, int pageNumber, int pageSize);
        Task <List <Store >> GetFilterRequestStoresByUserAsync(string userId, enStoreStatus storeStatus);
        Task <bool > IsPhoneNumberExistAsync(string phoneNumber);
        Task <bool > IsEmailExistAsync(string email);
        Task <Store > GetUnActiveStoreByAdminAsync(string ownerId);
        Task <List <StoreCoordinates >> GetStoreLocationAsync(List <int > ids);
        //Task<List<Store>>GetNearestStoreByUserIdAsync(decimalLatitude,decimalLongitude);
    }
}
