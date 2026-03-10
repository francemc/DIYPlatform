using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.WebAPI.Mapping;
using DIYPlatform.BL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Newtonsoft.Json.Linq;

namespace DIYPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AreaController : ControllerBase
    {
        
            private readonly AppDbContext _dbContext;

            public AreaController(AppDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            [HttpGet("[action]")]
            [Authorize]
            public ActionResult<IEnumerable<AreaDto>> List()
            {
                try
                {
                    var dbAreas = _dbContext.Areas;

                    var areas = AreaMapping.MapToBL(dbAreas);

                    return Ok(areas);
                }
                catch (Exception ex)
                {
                    return StatusCode(
                        StatusCodes.Status500InternalServerError,
                        "There has been a problem while fetching the data you requested");
                }
            }
            [HttpPost()]
            [Authorize(Roles = "Admin")]
            public ActionResult<AreaDto> Add(AreaDto areadto)
                {
                    try
                    {
                        var dbarea = AreaMapping.MapToDAL(areadto);

                        _dbContext.Areas.Add(dbarea);

                        _dbContext.SaveChanges();

                        areadto = AreaMapping.MapToBL(dbarea);

                        return Ok(areadto); 


               
                    }
                catch(Exception ex)
                    {
                        return StatusCode(
                            StatusCodes.Status500InternalServerError,
                            "There has been a problem while fetching the data you requested");

                    }

             

            }
            [HttpPut("{n}")]
            [Authorize(Roles="Admin")]
            public ActionResult<AreaDto> Edit(int n, AreaDto areadto )
            {
                try
                {
                    var area = _dbContext.Areas.FirstOrDefault(x => x.Id == n);
                    if (area == null) return NotFound();

                    area.Name = areadto.Name;

                    _dbContext.SaveChanges();
                    var result = AreaMapping.MapToBL(area);
                    return Ok(result);

                }
                catch (Exception ex)
                {
                   return StatusCode(500, ex.Message);
                }
                
            
            }
            [HttpDelete("{n}")]
            [Authorize(Roles = "Admin")]
            public ActionResult<AreaDto> Delete(int n)
                {
                try
                {
                    var area = _dbContext.Areas.Include(x => x.Models).FirstOrDefault(x => x.Id == n ) ;
                    if (area == null)
                        return NotFound();
                    if (area.Models != null && area.Models.Any())
                    {
                        return BadRequest("You can´not delete this Area, has projects dependencies .");
                    }


                _dbContext.Models.RemoveRange(area.Models); // First remove "child" items
                    _dbContext.Areas.Remove(area); // Then remove "parent"
                    _dbContext.SaveChanges();

                    var result = AreaMapping.MapToBL(area);

                    return Ok(result);
                }catch(Exception ex)
                {
                    return StatusCode(500, ex.Message);
                }
            }

    }
    
}
