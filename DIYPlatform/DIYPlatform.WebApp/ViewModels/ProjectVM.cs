
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace DIYPlatform.WebApp.ViewModels
{
    public class ModelVM
    {

        public int Id { get; set; }
        [Display(Name = "Model Name")]
        public string Title { get; set; }
        [Display(Name = "Description")]
        public string Description { get; set; }
        [Display(Name = "Area")]
        public string Area { get; set; }
        [Display(Name = "Tags")]
        public List<string> Tags { get; set; }
        [Display(Name = "Comments")]
        public List<string> Comments { get; set; }

        [Display(Name = "Created By")]
        public string? CreatedBy { get; set; }
       
    }
}
