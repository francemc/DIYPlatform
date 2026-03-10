using System.ComponentModel.DataAnnotations;
namespace DIYPlatform.WebAPI.Dtos
{
    public class CreateCommentDto
    {
        [Required]
        public int ModelId { get; set; }

        [Required]
        public string Content { get; set; }
    }
}
