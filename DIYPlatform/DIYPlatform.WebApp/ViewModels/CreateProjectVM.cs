using System.ComponentModel.DataAnnotations;

namespace DIYPlatform.WebApp.ViewModels
{
    public class CreateModelVM
    {
        [Required(ErrorMessage = "Title is required")]
        [Display(Name = "Tag Name")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required")]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Area is required")]
        [Display(Name = "Area")]
        public int AreaId { get; set; }

        [Required(ErrorMessage = "Tags are required")]
        [Display(Name = "Tags")]
        public List<int> Tags { get; set; }
    }
}
