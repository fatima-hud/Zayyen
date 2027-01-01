public class DeleteProductCommand : IRequest<Result>
{
    public int ProductId { get; set; }
}