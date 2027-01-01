namespace Zayyen.Application.Dto.Product.Response
{
    public class FilterOptionsDto
    {
        public List<FilterOptionDto> Types { get; set; } = new();

        public List<FilterOptionDto> Sizes { get; set; } = new();

        public List<string> Colors { get; set; } = new();
    }

    public class FilterOptionDto
    {
        public int Value { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}