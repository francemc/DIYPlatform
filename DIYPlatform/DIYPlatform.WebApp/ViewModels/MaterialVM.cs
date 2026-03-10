using System.ComponentModel.DataAnnotations;
namespace DIYPlatform.WebApp.ViewModels
{
    public class TagVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(128, ErrorMessage = "Name cannot be longer than 128 characters")]
        [Display(Name = "Tag Name")]
        public string Name { get; set; }
    }
}

