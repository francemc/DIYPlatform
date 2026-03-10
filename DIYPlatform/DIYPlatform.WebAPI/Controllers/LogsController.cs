using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DIYPlatform.BL.Models;
using DIYPlatform.WebAPI.Dtos;
using System.Collections.Generic;
using System.Linq;

namespace DIYPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class LogsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public LogsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("{id}")]
        public ActionResult<Log> GetById(int id)
        {
            var log = _db.Logs.Find(id);
            if (log == null)
                return NotFound();

            return Ok(log);
        }

       
        [HttpGet("[action]/{n}")]
        public ActionResult Get(int n, int orderBy = 0)
        {
            IQueryable<Log> query = _db.Logs;

            // orderBy: 0 = Timestamp desc (default), 1 = Level asc
            if (orderBy == 1)
                query = query.OrderBy(l => l.Level);
            else
                query = query.OrderByDescending(l => l.Timestamp);

            var logs = query.Take(n).ToList();

            return Ok(logs);
        }

        [HttpGet("count")]
        [Authorize(Roles = "Admin")]
        public ActionResult GetLogCount()
        {
            int count = _db.Logs.Count();
            return Ok(count);
        }
    }

}
