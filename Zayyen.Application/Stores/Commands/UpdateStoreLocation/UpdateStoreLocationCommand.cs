using Zayyen.Application.Dto.Store.Response;

namespace Zayyen.Application.Stores.Commands.UpdateStoreLocation
{
    public class UpdateStoreLocationCommand : IRequest<Result<ResponseStoreLocationDto>>
    {
        public int StoreId { get; set; }

        public double Latitude { get; set; }
        
        public double Longitude { get; set; }
     
    }
}
