namespace Zayyen.Application.Stores.Commands.SoftDeleteStore
{
    public class SoftDeleteStoreCommand : IRequest<Result>
    {
        public int StoreId { get; set; }
    }
}
