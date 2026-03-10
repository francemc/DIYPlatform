using DIYPlatform.BL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DIYPlatform.WebApp.Controllers
{
    public class AjaxTestController : Controller
    {
        private readonly AppDbContext _context;
        public IActionResult Index()
        {
            return View();
        }

        public AjaxTestController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult AjaxHtml()
        {
            return View();
        }
    }
}
