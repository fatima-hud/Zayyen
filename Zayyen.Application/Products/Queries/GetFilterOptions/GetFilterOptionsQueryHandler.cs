using Zayyen.Application.Dto.Product.Response;

public class GetFilterOptionsQueryHandler : IRequestHandler<GetFilterOptionsQuery, Result<FilterOptionsDto>>
{
    private readonly IProductRepository _productRepository;

    public GetFilterOptionsQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<FilterOptionsDto>> Handle(GetFilterOptionsQuery request, CancellationToken cancellationToken)

    {
        var dto = new FilterOptionsDto
        {
            Types = Enum.GetValues<enType>()
                .Select(t => new FilterOptionDto
                {
                    Value = (int)t,
                    Name = t.ToString()
                })
                .ToList(),

            Sizes = Enum.GetValues<enSize>()
                .Select(s => new FilterOptionDto
                {
                    Value = (int)s,
                    Name = s.ToString()
                })
                .ToList(),

            Colors = await _productRepository.GetDistinctColorsAsync(cancellationToken)
        };

        return Result<FilterOptionsDto>.Success(dto, "Success");
    }
}