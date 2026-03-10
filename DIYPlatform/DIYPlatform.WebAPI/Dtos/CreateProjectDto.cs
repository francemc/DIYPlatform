using System.ComponentModel.DataAnnotations;

namespace DIYPlatform.WebAPI.Dtos
{
    public class CreateModelDto
    {
        [Required(ErrorMessage ="Title is required")]
        public string Title { get; set; }

        [Required(ErrorMessage ="Description is required")]
        public string Description { get; set; }

        [Required(ErrorMessage ="Area is required")]
        public int AreaId { get; set; }

        [Required(ErrorMessage = "Tags are required")]
        public List<int> Tags { get; set; }

    }
}
