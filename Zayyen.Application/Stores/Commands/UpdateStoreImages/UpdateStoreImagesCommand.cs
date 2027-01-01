using Microsoft.AspNetCore.Http;
using Zayyen.Application.Dto.Store.Response;

namespace Zayyen.Application.Stores.Commands.UpdateStoreImages
{
    public class UpdateStoreImagesCommand : IRequest<Result<ResponseGetStoreImagesDto>>
    {
        public int StoreId { get; set; }
        public IFormFile? FeaturedImage { get; set; }

        public IFormFile? Logo { get; set; }

    }
}
