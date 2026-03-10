using System.ComponentModel.DataAnnotations;
namespace DIYPlatform.WebApp.ViewModels
{
    public class EditModelVM
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Model Name")]
        public string Title { get; set; }

        [Required]
        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required]
        [Display(Name = " Area")]
        public int AreaId { get; set; }

        [Required]
        [Display(Name = "Tags")]
        public List<int> TagIds { get; set; }  // Lista de Tag IDs para edición

      
    }
}

