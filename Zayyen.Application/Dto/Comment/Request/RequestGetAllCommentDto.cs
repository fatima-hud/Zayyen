using System.ComponentModel.DataAnnotations;
namespace Zayyen.Application.Dto.Comment.Request
{
    public class RequestGetAllCommentDto
    {
        [Required]
        public int ProductId { get; set; }
      
        [Required]
        public int PageNumber { get; set; }
       
        [Required]
        public int PageSize { get; set; }

    }
}
