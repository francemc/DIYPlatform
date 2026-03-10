using AutoMapper;
using DIYPlatform.BL.Models;
using DIYPlatform.WebApp.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Newtonsoft.Json;
using System.Reflection.Metadata;
using System.Security.Claims;

namespace DIYPlatform.WebApp.Controllers
{
    public class CommentController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public CommentController(AppDbContext context,  IMapper _mapper)
        {
            _context = context;
        }
        public ActionResult Index()
        {
            try
            {
                CommentVM? newComment = null;

                if (TempData.ContainsKey("newComment"))
                {
                    newComment = JsonConvert.DeserializeObject<CommentVM>((string)TempData["newComment"]);
                }

                ViewBag.NewComment = newComment;

                var comments = _context.Comments.OrderByDescending(x => x.PostedAt).Select(x => new CommentVM
                {
                    Id = x.Id,
                    Content = x.Content,
                    CreatedAt = x.PostedAt,
                    ModelId = x.ModelId,
                    Username = x.User.Username // Asegúrate de incluir .Include(u => u.User) si necesario
                }).ToList();

                return View(comments);
            }
            catch(Exception ex) {

                throw ex; 
            }
        }


        public ActionResult Add(int projectId)
        {
            var model = new CommentVM
            {
                ModelId = projectId
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Add(CommentVM model)
        {
            if (!ModelState.IsValid)
            {
                // Si el modelo no es válido, regresa a la vista "Add" con el modelo actual
                return View("Add", model);
            }

            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdString, out int userId))
            {
                return Unauthorized();
            }

            var comment = _mapper.Map<FriendRequest>(model);
            comment.UserId = userId;
            comment.PostedAt = DateTime.Now;

            _context.Comments.Add(comment);
            _context.SaveChanges();

            TempData["newComment"] = JsonConvert.SerializeObject(new
            {
                Content = comment.Content,
                PostedAt = comment.PostedAt,
                ModelId = comment.ModelId
            });

            return RedirectToAction("CommentConfirmation");
        }

        public ActionResult CommentConfirmation()
        {
            return View(); 
        }
    }
}