namespace Zayyen.Application.Dto.Admin.Response
{
    public class ResponseGetAllSizeByAdminDto
    {
        public int ProductVariantId { get; set; }

        public enSize? Size { get; set; }

        public int Quantity { get; set; }

        public bool IsFoundProduct { get; set; }
    }
}