using DIYPlatform.WebApp.Services;
using DIYPlatform.BL.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using System.Text;

namespace DIYPlatform.WebApp.Services
{
    public class Caching : ICaching
    {
        private readonly AppDbContext _context;
        private readonly IHttpContextAccessor _contextAccessor;

        public Caching(AppDbContext context, IHttpContextAccessor contextAccessor)
        {
            _context = context;
            _contextAccessor = contextAccessor;
        }

        public List<SelectListItem> GetAreaListItems()

        {
            var httpContext = _contextAccessor.HttpContext;
            var AreaListItemsJson = httpContext.Session.GetString("AreaListItems");

            List<SelectListItem> AreaListItems;
            if (AreaListItemsJson == null)
            {
                AreaListItems = _context.Areas
                    .Select(x => new SelectListItem
                    {
                        Text = x.Name,
                        Value = x.Id.ToString()
                    }).ToList();

                httpContext.Session.SetString("AreaListItems", AreaListItems.ToJson());
            }
            else
            {
                AreaListItems = AreaListItemsJson.FromJson<List<SelectListItem>>();
            }

            return AreaListItems;
        }


        public  List<SelectListItem> GetTagListItems()
        {
            var httpContext = _contextAccessor.HttpContext;
            var TagListItemsJson = httpContext.Session.GetString("TagListItems");

            List<SelectListItem> TagListItems;
            if (TagListItemsJson == null)
            {
                TagListItems = _context.Tags
                    .Select(x => new SelectListItem
                    {
                        Text = x.Name,
                        Value = x.Id.ToString()
                    }).ToList();

                httpContext.Session.SetString("TagListItems", TagListItems.ToJson());


            }
            else
            {
                TagListItems = TagListItemsJson.FromJson<List<SelectListItem>>();
            }
            return TagListItems;
        }

    }
}
