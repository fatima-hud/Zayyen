using Microsoft.AspNetCore.Http;
using Zayyen.Application.Dto.RequestStore.Response;

namespace Zayyen.Application.StoreRequests.Commands.AddStoreRequest
{
    public class AddStoreRequestCommand : IRequest<Result<ResponseRequestStoreDto>>
    {
        public string StoreName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public IFormFile FeaturedImage { get; set; } = null!;
        public IFormFile Logo { get; set; } = null!;
        public TimeSpan WorkingHoursStart { get; set; }
        public TimeSpan WorkingHoursEnd { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public IFormFile NationalIdFrontImage { get; set; } = null!;
        public IFormFile NationalIdBackImage { get; set; } = null!;
        public IFormFile StoreLicense { get; set; } = null!;
    }
}
