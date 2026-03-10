using DIYPlatform.BL.Models;
using Microsoft.EntityFrameworkCore;

namespace DIYPlatform.BL.Services
{
    public class ModelRepository :IModelRepository
    {
        private readonly AppDbContext _context; 
        public ModelRepository(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Model> GetAll()
        {
            var projects = _context.Models
                .Include(x => x.Area)
            .Include(x => x.ModelTags).ThenInclude(pm => pm.Tag)
            .Include(x => x.Comments).ThenInclude(c => c.User)
            .Include(x => x.CreatedByUser);
            return projects; 

        }
        public Model Get(int id)
        {
            var Model = _context.Models
            .Include(x => x.Area)
            .Include(x => x.ModelTags).ThenInclude(pm => pm.Tag)
            .Include(x => x.Comments).ThenInclude(c => c.User)
            .Include(x => x.CreatedByUser)
            .FirstOrDefault(x => x.Id == id);

            return Model; 
        }
        public Model Add( string title, string description, int areaId, int userId)
        {
            var project = new Model
            {
                Title = title,
                Description = description,
                AreaId = areaId,
                CreatedByUserId = userId

            };
          

            return project; 
        }
        public Model Modify(int id,string title,string description,int areaId, IEnumerable<int> materialIds)
        {
            var project = _context.Models.Include(x => x.ModelTags).FirstOrDefault(x => x.Id == id);
            project.Title = title;
            project.Description = description;
            project.AreaId = areaId; 

            _context.RemoveRange(project.ModelTags);
            var projectTags = materialIds.Select(x => new ModelTag { ModelId = id, TagId = x }); 
            foreach(var material in projectTags)
            {
                project.ModelTags.Add(material); 
            }
            _context.SaveChanges();

            return project; 
        }


        public Model Remove(int id)
        {
            var project = _context.Models
                .Include(p => p.ModelTags)
               .Include(p => p.Comments)
               .FirstOrDefault(x => x.Id == id);
            _context.Comments.RemoveRange(project.Comments);
            _context.ModelTags.RemoveRange(project.ModelTags);
            _context.Models.Remove(project);

            _context.SaveChanges();
            return project; 
        }
    }
}
