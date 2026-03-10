using System.ComponentModel.DataAnnotations;

namespace DIYPlatform.WebApp.ViewModels
{
    public class LoginVM
    {
        [Required(ErrorMessage = "User name is required")]
        [Display(Name = "Username")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required")]
        [StringLength(256, MinimumLength = 8, ErrorMessage = "Password should be at least 8 characters long")]
        [Display(Name = "Password")]
        public string Password { get; set; }

        public string ReturnUrl { get; set; }
    }
}
