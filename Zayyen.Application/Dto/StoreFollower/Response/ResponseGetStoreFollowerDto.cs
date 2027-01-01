namespace Zayyen.Application.Dto.StoreFollower.Response
{
    public class ResponseGetStoreFollowerDto
    {
        public int Id { get; set; }

        public int StoreId { get; set; }

        public bool IsFollow { get; set; }
    }
}