using DIYPlatform.BL.Models;

namespace DIYPlatform.BL.Services
{
   public interface IModelRepository
    {
        public IEnumerable<Model> GetAll();
        public Model Get(int id);
        public Model Add( string title, string description, int areaId, int userId);
        public Model Modify(int id, string title, string description, int areaId, IEnumerable<int> materialIds); 
        public  Model Remove(int id);
       
    }
}

