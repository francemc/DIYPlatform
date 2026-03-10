using System.ComponentModel.DataAnnotations;
namespace DIYPlatform.WebAPI.Dtos
{
    public class TagDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        public string Name { get; set; }
    }
}
