using DIYPlatform.BL.Models;

namespace DIYPlatform.WebAPI.Service
{
    public class LoggingService
    {
        private readonly AppDbContext _db;
        public LoggingService(AppDbContext db) => _db = db;

        public void Log(int level, string message)
        {
            _db.Logs.Add(new Log
            {
                Timestamp = DateTime.UtcNow,
                Level = level,
                Message = message
            });
            
            _db.SaveChanges();
        }
    }
}
