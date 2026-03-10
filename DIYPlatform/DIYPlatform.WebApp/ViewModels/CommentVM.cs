using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
namespace DIYPlatform.WebApp.ViewModels
{
    public class CommentVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage ="content can´t not be empty")]
        [Display(Name = "Content")]
        public string Content { get; set; }
       
        public int UserId { get; set; } //
        [Display(Name = "Username")]
        public string? Username { get; set; }
        [Display(Name = "Create at")]
        public DateTime CreatedAt { get; set; }

        public int ModelId { get; set; }
    }
}