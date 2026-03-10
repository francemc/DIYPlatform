using Humanizer.Localisation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using DIYPlatform.BL.Models;
using DIYPlatform.WebApp.ViewModels;

namespace DIYPlatform.WebApp.Controllers
{
    [Authorize]
    public class AreaController : Controller
    {
        private readonly AppDbContext _context;

        public AreaController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AreaController
        public ActionResult Index()
        {
            try
            {
                if (TempData.ContainsKey("newArea"))
                {
                    var newArea = ((string)TempData["newArea"]).FromJson<AreaVM>();
                }
                var AreaVms = _context.Areas.Select(x => new AreaVM
                {
                    Id = x.Id,
                    Name = x.Name,
                }).ToList();

                return View(AreaVms);
            }
            catch (Exception )
            {
                throw ;
            }
        }

        

        // GET: AreaController/Create
        public ActionResult Add()
        {
            return View();
        }

        // POST: AreaController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(AreaVM Area)
        {
           
            
                if (!ModelState.IsValid)
                    return View(Area);
                if (_context.Areas.Any(a => a.Name.ToLower() == Area.Name.Trim().ToLower()))
                {
                    ModelState.AddModelError("Name", "An Area with this name already exists.");
                    return View(Area);
                }
                var newArea = new Area
                {
                    Name = Area.Name
                };

                _context.Areas.Add(newArea);

                _context.SaveChanges();

                TempData["newArea"] = newArea.ToJson();

                return RedirectToAction(nameof(Index));
            
           
        }

        // GET: AreaController/Edit/5
        public ActionResult Edit(int id)
        {
            try
            {
                var Area = _context.Areas.FirstOrDefault(x => x.Id == id);
                var AreaVM = new AreaVM
                {
                  
                    Name = Area.Name
                };

                return View(AreaVM);
            }
            catch (Exception )
            {
                throw ;
            }
        }

        // POST: AreaController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
         public ActionResult Edit(int id, AreaVM Area)
         {
             
                if (!ModelState.IsValid)
                    return View(Area);
                if (_context.Areas.Any(a => a.Name.ToLower() == Area.Name.Trim().ToLower() && a.Id != id))
                {
                    ModelState.AddModelError("Name", "An Area with this name already exists.");
                    return View(Area);
                }
            var dbArea = _context.Areas.FirstOrDefault(x => x.Id == id);
                 dbArea.Name = Area.Name;

                 _context.SaveChanges();

                 return RedirectToAction(nameof(Index));
             
         } 

        // GET: AreaController/Delete/5
    
        public ActionResult Delete(int id)
        {
            try
            {
                var Area = _context.Areas.FirstOrDefault(x => x.Id == id);
                var AreaVM = new AreaVM
                {
                    Id = Area.Id,
                    Name = Area.Name
                };

                return View(AreaVM);
            }
            catch (Exception )
            {
                throw ;
            }
        }

        // POST: AreaController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, AreaVM Area)
        {
            try
            {
                var dbArea = _context.Areas.Include(a => a.Models).FirstOrDefault(x => x.Id == id);

                if (dbArea.Models.Any())
                {
                    ModelState.AddModelError("", "Cannot delete this area because it is associated with one or more projects.");
                    return View(new AreaVM { Id = dbArea.Id, Name = dbArea.Name });
                } // Or redirect with error
            
                _context.Areas.Remove(dbArea);

                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception )
            {
                throw ;
            }
        } 
    }
}
