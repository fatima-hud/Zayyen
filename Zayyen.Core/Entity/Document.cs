namespace Zayyen.Core.Entity
{
    public class Document
    {
        public int Id { get; set; }

        public int StoreId { get; set; }

        public Store Store { get; set; } = null!;

        public string FilePath { get; set; } = string.Empty;

        public enFileDocumentType FileType { get; set; }

        public enDocumentOwnerType OwnerType { get; set; }
    }
}
