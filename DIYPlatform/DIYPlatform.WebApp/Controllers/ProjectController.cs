using AutoMapper;
using DIYPlatform.BL.Models;
using DIYPlatform.BL.Services;
using DIYPlatform.WebApp.Services;
using DIYPlatform.WebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;



namespace DIYPlatform.WebApp.Controllers
{
    public class ModelController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;
        private readonly IModelRepository _projectRepo;
        private readonly ICaching _caching; 
        public ModelController(AppDbContext context, IConfiguration configuration, IMapper mapper, IModelRepository projectrepo, ICaching caching)
        {
            _context = context;
            _configuration = configuration;
            _mapper = mapper;
            _projectRepo = projectrepo;
            _caching = caching; 

        }

     

        // GET: ModelController
        public ActionResult Index(SearchVM searchVm)
        {
            try
            {
                PrepareSearchViewmodel(searchVm);
                return View(searchVm);
            
          
            }
            catch (Exception ex)
            {
            throw ex;
            }
        }

       public ActionResult GetModelsByArea(string area)
        {
            try
            {
                IEnumerable<Model> Models = _context.Models
                    .Include(x => x.Area)
                    .Include(x => x.ModelTags).ThenInclude(xl => xl.Tag);

               

                var ModelVms =
                    Models.Select(x => new ModelVM
                    {
                        Id = x.Id,
                        Title = x.Title,
                        Description = x.Description,
                        Area = x.Area.Name,
                        Tags = x.ModelTags.Select(x => x.Tag.Name).ToList()
                    })
                    .ToList();

                return View("Index", ModelVms);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public ActionResult Search(SearchVM searchVm)
        {
            try
            {
                PrepareSearchViewmodel(searchVm);

                return View("Index", searchVm);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ActionResult SearchPartial(SearchVM searchVm)
        {
            try
            {
                PrepareSearchViewmodel(searchVm);

                return PartialView("_SearchPartial", searchVm);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void PrepareSearchViewmodel(SearchVM searchVm)
        {
            IQueryable<Model> Models = _context.Models
                .Include(x => x.Area)
                .Include(x => x.ModelTags)
                .ThenInclude(pm => pm.Tag);

            // Apply search filter if Q is not null or empty
            if (!string.IsNullOrEmpty(searchVm.Q))
            {
                var q = searchVm.Q.Trim();
                Models = searchVm.OrderBy?.ToLower() switch
                {
                    "title" => Models.Where(x => x.Title.Contains(q)),
                    "description" => Models.Where(x => x.Description.Contains(q)),
                    "area" => Models.Where(x => x.Area.Name.Contains(q)),
                    "material" => Models.Where(x => x.ModelTags.Any(pm => pm.Tag.Name.Contains(q))),
                    _ => Models.Where(x => x.Title.Contains(q)), // Default search by title
                };
            }

            // Get count before ordering and paging
            var filteredCount = Models.Count();

            // Apply ordering
            if (!string.IsNullOrEmpty(searchVm.OrderBy))
            {
                Models = searchVm.OrderBy.ToLower() switch
                {
                    "id" => Models.OrderBy(x => x.Id),
                    "title" => Models.OrderBy(x => x.Title),
                    "area" => Models.OrderBy(x => x.Area.Name),
                    _ => Models // Default ordering (could add .OrderBy(x => x.Id) or similar if needed)
                };
            }

            // Calculate pagination values
            searchVm.LastPage = (int)Math.Ceiling(1.0 * filteredCount / searchVm.Size);
            searchVm.Page = Math.Max(1, searchVm.Page);
            if (searchVm.Page > searchVm.LastPage)
                searchVm.Page = searchVm.LastPage;

            // Apply pagination
            var ModelsList = Models
                .Skip((searchVm.Page - 1) * searchVm.Size)
                .Take(searchVm.Size)
                .ToList();

            // Map to view models
            searchVm.Models = _mapper.Map<List<ModelVM>>(ModelsList);


            // Pager configuration
            var expandPages = _configuration.GetValue<int>("Paging:ExpandPages");
            searchVm.LastPage = (int)Math.Ceiling(1.0 * filteredCount / searchVm.Size);
            searchVm.FromPager = searchVm.Page > expandPages
                ? searchVm.Page - expandPages
                : 1;
            searchVm.ToPager = (searchVm.Page + expandPages) < searchVm.LastPage
                ? searchVm.Page + expandPages
                : searchVm.LastPage;
        }
        // GET: ModelController/Details/5
        public ActionResult Details(int id)

        {
            var project = _projectRepo.Get(id);
            var projectVM = _mapper.Map<ModelVM>(project);
            return View(projectVM);
        }

        // GET: ModelController/Create
        public ActionResult Add()
        {
            try
            {
                ViewBag.AreaDdlItems = _caching.GetAreaListItems();
                ViewBag.TagDdlItems = _caching.GetTagListItems();

                return View(new CreateModelVM());
            }
            catch (Exception)
            {
                throw;
            }
            
        }

        // POST: ModelController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(CreateModelVM Model)
        {
            
            
                if (!ModelState.IsValid)
                {
                    ViewBag.AreaDdlItems = _caching.GetAreaListItems();
                    ViewBag.TagDdlItems = _caching.GetTagListItems();

                    ModelState.AddModelError("", "Failed to create Model");

                    return View(Model);
                }
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);

                var newModel= _projectRepo.Add(
                            Model.Title,
                            Model.Description,
                            Model.AreaId,
                            userId);

               newModel.ModelTags  = Model.Tags.Select(id => new ModelTag { TagId = id }).ToList();

                _context.Models.Add(newModel);

                _context.SaveChanges();

  

                return RedirectToAction(nameof(Index));
         
        }

        // GET: ModelController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.AreaDdlItems = _caching.GetAreaListItems();
            ViewBag.TagDdlItems = _caching.GetTagListItems();

            var Model = _projectRepo.Get(id); 
            var editVM = _mapper.Map<EditModelVM>(Model);
           // editVM.TagIds = Model.ModelTags.Select(pm => pm.TagId).ToList();

            return View(editVM);
        }

        // POST: ModelController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit( int id, EditModelVM model)
        {
            try
            {
                _projectRepo.Modify(
                    id,
                    model.Title,
                    model.Description,
                    model.AreaId,
                    model.TagIds
                    ); 
               

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.AreaDdlItems = _caching.GetAreaListItems();
                ViewBag.TagDdlItems = _caching.GetTagListItems();
                return View(model);
            }
        }

        // GET: ModelController/Delete/5
        public ActionResult Delete(int id)
        {
            var Model = _projectRepo.Get(id); 

            var ModelVM = _mapper.Map<ModelVM>(Model);

            return View(ModelVM);
        }

        // POST: ModelController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Model project)
        {
            try
            {
                _projectRepo.Remove(id); 

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }
    }
}
