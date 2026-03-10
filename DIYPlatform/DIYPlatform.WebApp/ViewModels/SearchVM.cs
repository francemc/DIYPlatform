
using System.ComponentModel.DataAnnotations;

namespace DIYPlatform.WebApp.ViewModels
{
    public class SearchVM
    {
        public string Q { get; set; }
        [Display(Name = "Order By")]
        public string OrderBy { get; set; } = "";
        [Display(Name = "Page")]
        public int Page { get; set; } = 1;
        [Display(Name = "Size")]
        public int Size { get; set; } = 10;
        [Display(Name = "Last Page")]
        public int LastPage { get; set; }
        [Display(Name = "From Pager")]
        public int FromPager { get; set; }
        [Display(Name = "To Pager")]
        public int ToPager { get; set; }
        [Display(Name = "Submit")]
        public string Submit { get; set; }
        [Display(Name = "Models")]
        public IEnumerable<ModelVM> Models { get; set; }
    }
}