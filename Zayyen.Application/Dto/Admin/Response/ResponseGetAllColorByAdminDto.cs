namespace Zayyen.Application.Dto.Admin.Response
{
    public class ResponseGetAllColorByAdminDto
    {
        public int ProductImageId { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public List<ResponseGetAllSizeByAdminDto>? Sizes { get; set; }
    }
}