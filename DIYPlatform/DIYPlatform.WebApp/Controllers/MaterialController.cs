using Humanizer.Localisation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NuGet.Protocol;
using DIYPlatform.BL.Models;
using DIYPlatform.WebApp.ViewModels;
using AutoMapper;
namespace DIYPlatform.WebApp.Controllers
{
    public class TagController : Controller
    {
        private readonly AppDbContext _dbContext;
        private readonly IMapper _mapper;
        public TagController(AppDbContext dbContext,IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper; 

        }

        
        public ActionResult Index()
        {
            try
            {
                if (TempData.ContainsKey("newTag"))
                {
                    var newTag = ((string)TempData["newTag"]).FromJson<TagVM>();
                }
                var TagVms = _dbContext.Tags.Select(x => new TagVM
                {
                    Id = x.Id,
                    Name = x.Name,
                }).ToList();
                

                return View(TagVms);
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        // GET: TagController/Add
        public ActionResult Add()
        {
            return View();
        }

        // POST: TagController/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(TagVM Tag)
        {
            if (!ModelState.IsValid)
                return View(Tag);

            if (_dbContext.Tags.Any(m => m.Name.ToLower() == Tag.Name.Trim().ToLower()))
            {
                ModelState.AddModelError("Name", "A Tag with this name already exists.");
                return View(Tag);
            }

            var newTag = _mapper.Map<Tag>(Tag);

            _dbContext.Tags.Add(newTag);

                _dbContext.SaveChanges();

                TempData["newTag"] = newTag.ToJson();

                return RedirectToAction(nameof(Index));
           
        }




        public ActionResult Edit(int id)
        {
            try
            {
                var material = _dbContext.Tags.FirstOrDefault(x => x.Id == id);
                var materialVm = new TagVM
                {

                    Name = material.Name
                };

                return View(materialVm);
            

            }
            catch (Exception ex)
            {
                
                throw ex;
            }


        }
        // POST: TagController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, TagVM material)
        {
            if (!ModelState.IsValid)
                return View(material);
            if (_dbContext.Tags.Any(m => m.Name.ToLower() == material.Name.Trim().ToLower() && m.Id != id))
            {
                ModelState.AddModelError("Name", "A Tag with this name already exists.");
                return View(material);
            }

            var dbmaterial = _dbContext.Tags.FirstOrDefault(x => x.Id == id);
            _mapper.Map(material, dbmaterial);

            _dbContext.SaveChanges();

                return RedirectToAction(nameof(Index));
           
        }


        // GET: TagController/Delete/5

        public ActionResult Delete(int id)
        {
            try
            {
                var Tag = _dbContext.Tags.FirstOrDefault(x => x.Id == id);
                var TagVM = new TagVM
                {
                    Name = Tag.Name
                };

                return View(TagVM);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // POST: TagController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, TagVM Tag)
        {
            try
            {
                var dbTag = _dbContext.Tags
                    .Include(m => m.ModelTags)
                    .FirstOrDefault(x => x.Id == id);

                if (dbTag.ModelTags.Any())
                {
                    ModelState.AddModelError("", "Cannot delete this material because it is used in one or more projects.");
                    return View(new TagVM
                    {
                        Id = dbTag.Id,
                        Name = dbTag.Name
                    });
                }

                _dbContext.Tags.Remove(dbTag);

                _dbContext.SaveChanges();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

