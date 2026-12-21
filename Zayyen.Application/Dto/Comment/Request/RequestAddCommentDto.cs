using System.ComponentModel.DataAnnotations;
namespace Zayyen.Application.Dto.Comment.Request
{
    public class RequestAddCommentDto
    {
        [Required]
        public string Content { get; set; } = string.Empty;
       
        [Required]
        public int ProductId { get; set; }
      
    }
}
