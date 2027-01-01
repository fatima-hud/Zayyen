namespace Zayyen.Application.Dto.StoreCategory.Response
{
    public class ResponseGetStoreCategoryDto
    {
        public int Id { get; set; }

        public int StoreId { get; set; }

        public int CategoryId { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}