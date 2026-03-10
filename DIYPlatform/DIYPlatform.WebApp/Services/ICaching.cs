using Microsoft.AspNetCore.Mvc.Rendering;


namespace DIYPlatform.WebApp.Services
{
    public interface ICaching
    {
        public List<SelectListItem> GetAreaListItems();
        public List<SelectListItem> GetTagListItems();
      //  public List<SelectListItem> GetTagListItems();
    }
}