using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using DIYPlatform.WebApp.ViewModels;
using DIYPlatform.BL.Models;
using DIYPlatform.WebApp.Security;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using AutoMapper;


namespace DIYPlatform.WebApp.Controllers
{
    public class UserController : Controller
    {

        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UserController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper; 
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Register(UserVM userVm)
        {


            if (userVm == null)
            {
                return BadRequest("User data is required.");
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var trimmedUsername = userVm.Username?.Trim();
            if (string.IsNullOrEmpty(trimmedUsername))
                return BadRequest("Username is required.");

            try
            {
                // Check if there is such a username in the database already

                if (_context.Users.Any(x => x.Username.Equals(trimmedUsername)))
                    return BadRequest($"Username {trimmedUsername} already exists");

                // Hash the password
                var b64salt = PasswordHashProvider.GetSalt();
                var b64hash = PasswordHashProvider.GetHash(userVm.Password, b64salt);

                
                var user = _mapper.Map<User>(userVm);
                user.Username = trimmedUsername;
                user.PwdSalt = b64salt;
                user.PwdHash = b64hash;

                // Add user and save Changes to database
                _context.Add(user);
                _context.SaveChanges();

                // Update DTO Id to return it to the client
                userVm.Id = user.Id;

                return RedirectToAction("RegisterConfirmation");

            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while registering the user :" + ex.Message);
            }
        }
        public IActionResult Login(string returnUrl)
        {
            var loginVm = new LoginVM
            {
                ReturnUrl = returnUrl
            };

            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginVM loginVm)
        {


            var existingUser = _context.Users.Include(x => x.Role).FirstOrDefault(x => x.Username == loginVm.Username);
            if (existingUser == null)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View();
            }

            // Check is password hash matches
            var b64hash = PasswordHashProvider.GetHash(loginVm.Password, existingUser.PwdSalt);
            if (b64hash != existingUser.PwdHash)
            {
                ModelState.AddModelError("", "Invalid username or password");
                return View();
            }

            var claims = new List<Claim>() {
                new Claim(ClaimTypes.Name, loginVm.Username),
                new Claim(ClaimTypes.Role, existingUser.Role.Name),
                new Claim(ClaimTypes.NameIdentifier, existingUser.Id.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties();

            // We need to wrap async code here into synchronous since we don't use async methods
            Task.Run(async () =>
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties)
            ).GetAwaiter().GetResult();

            if (loginVm.ReturnUrl != null)
                return LocalRedirect(loginVm.ReturnUrl);
            else if (existingUser.Role.Name == "Admin")
                return RedirectToAction("Index", "AdminHome");
            else if (existingUser.Role.Name == "User")
                return RedirectToAction("Index", "UserHome");
            else
                return View();
        }

        public IActionResult Logout()
        {
            Task.Run(async () =>
                await HttpContext.SignOutAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme)
            ).GetAwaiter().GetResult();

            return RedirectToAction("Index", "Home");
        }




        [Authorize]
        public IActionResult ProFileDetails()
        {
            var username = HttpContext.User.Identity.Name;

            var userDb = _context.Users.First(x => x.Username == username);
            var userVm = _mapper.Map<UserVM>(userDb);

            return View(userVm);
        }

        [Authorize]
        public IActionResult ProFileEdit(int id)
        {
            var userDb = _context.Users.First(x => x.Id == id);
            var userVm = _mapper.Map<UserVM>(userDb);

            return View(userVm);
        }

        [Authorize]
        [HttpPost]
        public IActionResult ProFileEdit(int id, UserVM userVm)
        {
            var userDb = _context.Users.First(x => x.Id == id);
            _mapper.Map(userVm, userDb);

            _context.SaveChanges();

            return RedirectToAction("ProFileDetails");
        }

        public JsonResult GetProFileData(int id)
        {
            var userDb = _context.Users.First(x => x.Id == id);
            return Json(new
            {
                userDb.FirstName,
                userDb.LastName,
                userDb.Email,
                userDb.Phone,
            });
        }

        [HttpPut]
        public ActionResult SetProFileData(int id, [FromBody] UserVM userVm)
        {
            var userDb = _context.Users.First(x => x.Id == id);
            userDb.FirstName = userVm.FirstName;
            userDb.LastName = userVm.LastName;
            userDb.Email = userVm.Email;
            userDb.Phone = userVm.Phone;

            _context.SaveChanges();

            return Ok();
        }

        [Authorize]
        public IActionResult ProFileDetailsPartial()
        {
            var username = HttpContext.User.Identity.Name;

            var userDb = _context.Users.First(x => x.Username == username);
            var userVm = new UserVM
            {
                Id = userDb.Id,
                Username = userDb.Username,
                FirstName = userDb.FirstName,
                LastName = userDb.LastName,
                Email = userDb.Email,
                Phone = userDb.Phone,
            };

            return PartialView("_ProFileDetailsPartial", userVm);
        }


        public ActionResult RegisterConfirmation()
        {
            return View();
        }
    }
}


    

