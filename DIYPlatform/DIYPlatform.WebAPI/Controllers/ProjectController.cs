using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.WebAPI.Mapping;
using DIYPlatform.BL.Models;
using DIYPlatform.WebAPI.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DIYPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModelController : ControllerBase
    {
        private readonly AppDbContext _dbContext;
        private readonly LoggingService _logger;
        public ModelController(AppDbContext dbContext, LoggingService logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }

        // GET: api/project
        [HttpGet("[action]")]
        [Authorize]
        public ActionResult<IEnumerable<ModelDto>> GetAllModels()
        {
            try
            {
                // Obtain role of user 
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;

                var query = ModelInfo();


                if (userRole != "Admin")
                {
                    // User only see approved projects 
                    query = query.Where(p => p.IsApproved);
                }
                


                var projects = ModelMapping.MapToBL(query);
                _logger.Log(1, "All projects retrieved.");

                return Ok(projects);
            }
            catch (Exception ex)
            {
                _logger.Log(3, $"Error retrieving all projects: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while fetching projects.");
            }
        }
        // GET: api/project/5
        [HttpGet("{id}")]
        [Authorize]
        public ActionResult<ModelDto> GetModel(int id)
        {
            try
            {
                var dbproject = ModelInfo()
                    .FirstOrDefault(x => x.Id == id);
                if (dbproject == null)
                {
                    _logger.Log(2, $"Model with id={id} not found.");
                    return NotFound($"Could not find project with id {id}");
                }
                var project = ModelMapping.MapToBL(dbproject);

                _logger.Log(1, $"Model with id={id} was retrieved.");

                return Ok(project);
            }
            catch (Exception ex)
            {
                _logger.Log(3, $"Error retrieving project ID={id}: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while retrieving the project.");
            }
        }


        //GET : Search 
        [HttpGet("[action]")]
        [Authorize]
        public ActionResult<IEnumerable<ModelDto>> Search(string searchPart , int page = 1, int pageSize = 10)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchPart))
                {
                    _logger.Log(2, "Empty search term.");
                    return BadRequest("Search term must not be empty.");
                }
                // Validación de parámetros de paginación
                if (page < 1 || pageSize < 1 || pageSize > 100)
                    return BadRequest("Invalid pagination parameters.");

                var dbModels = ModelInfo().Where(x => x.Title.Contains(searchPart) || x.Description.Contains(searchPart));
                var userRole = User.FindFirst(ClaimTypes.Role)?.Value;
                if (userRole != "Admin")
                {
                    dbModels = dbModels.Where(p => p.IsApproved);
                }
                // Total count (opcional, para frontend)
                int totalCount = dbModels.Count();

                // Aplicar paginación
                var pagedModels = dbModels
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();


                var projects = ModelMapping.MapToBL(dbModels);

                _logger.Log(1, $"Search performed with term: '{searchPart}'Page: {page}, PageSize: {pageSize}");
                return Ok(new
                {
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    Data = projects
                });
            }
            catch (Exception ex)
            {
                _logger.Log(3, $"Error during search: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred during the search.");
            }
        }


        // POST: api/project
        [HttpPost("[action]")]
        [Authorize]
        public ActionResult<ModelDto> CreateModel(CreateModelDto project)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.Log(2, "Invalid project model received.");
                    return BadRequest(ModelState);
                }

                var username = User.FindFirst(ClaimTypes.Name)?.Value;

                var user = _dbContext.Users
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Username == username);
                if (user == null)
                {
                    _logger.Log(2, "Unauthorized: user not found.");
                    return Unauthorized("Invalid user.");
                }
                var area = _dbContext.Areas.Find(project.AreaId);
                if (area == null)
                {
                    _logger.Log(2, $"Area with ID {project.AreaId} does not exist.");
                    return BadRequest($"Area with ID {project.AreaId} does not exist.");
                }

                var dbModel = ModelMapping.MapToDAL(project);
                


                // Validar si todos los Tag IDs existen
                var dbTags = _dbContext.Tags
                    .Where(m => project.Tags.Contains(m.Id))
                    .ToList();

                var missingTagIds = project.Tags.Except(dbTags.Select(m => m.Id)).ToList();

                if (missingTagIds.Any())
                {
                    _logger.Log(2, $"Tag IDs not found: {string.Join(", ", missingTagIds)}");
                    return BadRequest($"Some material IDs were not found: {string.Join(", ", missingTagIds)}");
                }
                dbModel.ModelTags = dbTags
                    .Select(x => new ModelTag { Tag = x })
                    .ToList();

                // if user roleId = 1 = Admin , project is approved
                dbModel.IsApproved = user.RoleId == 1;

                dbModel.CreatedByUserId = user.Id;


                _dbContext.Models.Add(dbModel);

                _dbContext.SaveChanges();
                _logger.Log(1, $"Model '{dbModel.Title}' created by '{user.Username}'.");


                var projectDto = ModelMapping.MapToBL(dbModel);

                return Ok(projectDto);
            }
            catch (Exception ex)
            {
                _logger.Log(3, $"Error creating project: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while creating the project.");

            }
        }
        // PUT: api/project/5/approve
        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public ActionResult ApproveModel(int id)
        {
            try
            {
                var dbproject = _dbContext.Models.FirstOrDefault(x => x.Id == id);

                if (dbproject == null)
                {
                    _logger.Log(2, $"Model with ID={id} not found for approval.");
                    return NotFound($"Model with ID={id} not found.");
                }

                dbproject.IsApproved = true;
                _dbContext.SaveChanges();

                _logger.Log(1, $"Model ID={id} approved.");

                return Ok($"Model ID={id} approved.");
            }
            catch (Exception ex)
            {
                _logger.Log(3, $"Error approving project ID={id}: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while approving the project.");
            }
        }

        // DELETE: api/project/5
        [HttpDelete("[action]/{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<ModelDto> DeleteModel(int id)
        {
            try
            {
                var dbModel = ModelInfo()
                 .FirstOrDefault(x => x.Id == id);

                if (dbModel == null)
                {
                    _logger.Log(2, $"Model with ID={id} not found for deletion.");
                    return NotFound($"Model with ID={id} not found.");
                }

                // Delete comments of proyect
                if (dbModel.Comments != null && dbModel.Comments.Any())
                {
                    _dbContext.Comments.RemoveRange(dbModel.Comments);
                }
                // Delete  materials from projects
                if (dbModel.ModelTags != null && dbModel.ModelTags.Any())
                {
                    _dbContext.ModelTags.RemoveRange(dbModel.ModelTags);
                }

                //delete project 
                _dbContext.Models.Remove(dbModel);

                var project = ModelMapping.MapToBL(dbModel);

                _dbContext.SaveChanges();

                _logger.Log(1, $"Model with id={id} has been deleted.");


                return Ok(project);
            }
            catch (Exception ex)
            {
                _logger.Log(3, $"Unexpected error deleting project ID={id}: {ex.Message}");
                return StatusCode(500, "An unexpected error occurred while deleting the project.");
            }
        }

        private IQueryable<Model> ModelInfo()
        {
            var query = _dbContext.Models
                     .Include("Area")
                     .Include("ModelTags")
                     .Include("ModelTags.Tag")
                     .Include("Comments")
                     .Include("Comments.User")
                     .Include("CreatedByUser");
            return query;
        }
    }
}
