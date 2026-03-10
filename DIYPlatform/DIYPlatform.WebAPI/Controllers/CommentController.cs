using DIYPlatform.WebAPI.Dtos;
using DIYPlatform.WebAPI.Mapping;
using DIYPlatform.BL.Models;
using DIYPlatform.WebAPI.Service;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DIYPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly AppDbContext _dbContext;

        public CommentController(AppDbContext context)
        {
            _dbContext = context;
        }
        //GET:api/Comment/ByModel/5
        [HttpGet("[action]/{projectId}")]
        [Authorize]
        public ActionResult<IEnumerable<CommentDto>> ListByModel(int projectId)
        {
            try
            {
                var dbComments = _dbContext.Comments
                    .Include(c => c.User)
                    .Where(c => c.ModelId == projectId)
                    .OrderByDescending(c => c.PostedAt)
                    .ToList();
                var comments = CommentMapping.MapToBL(dbComments);
                return Ok(comments);

            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error.");
            }
        }

        [HttpPost("[action]")]
        [Authorize(Roles ="User")]
        public ActionResult<CommentDto> Add(CreateCommentDto Commentdto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var username = User.FindFirst(ClaimTypes.Name)?.Value;
                var user = _dbContext.Users.FirstOrDefault(u => u.Username == username);

                if (user == null)
                    return Unauthorized();

                var projectExists = _dbContext.Models.Any(p => p.Id == Commentdto.ModelId);
                if (!projectExists)
                    return NotFound($"Model ID={Commentdto.ModelId} not found.");

                var dbComment = new FriendRequest
                {
                    Content = Commentdto.Content,
                    ModelId = Commentdto.ModelId,
                    UserId = user.Id,
                    PostedAt = DateTime.UtcNow

                };

                _dbContext.Comments.Add(dbComment);

                _dbContext.SaveChanges();

                var dto = CommentMapping.MapToBL(dbComment);

                return Ok(dto);


            }
            catch (Exception ex)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    "There has been a problem while fetching the data you requested");

            }
        }
        [HttpDelete("[action]/{n}")]
        [Authorize]
        public ActionResult<CommentDto> Delete(int n)
        {
            try
            {
                var Comment = _dbContext.Comments.Include(x => x.User).Include(c => c.Model).FirstOrDefault(x => x.Id == n);
                if (Comment == null)
                    return NotFound();


                _dbContext.Comments.Remove(Comment); // Then remove "parent"
                _dbContext.SaveChanges();


                var result = CommentMapping.MapToBL(Comment);

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }



    }
}
