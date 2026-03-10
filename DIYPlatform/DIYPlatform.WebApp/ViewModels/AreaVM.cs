using System.ComponentModel.DataAnnotations;
namespace DIYPlatform.WebApp.ViewModels
{
    public class AreaVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [Display(Name = "Area Name")]
        public string Name { get; set; }
       

    }
}