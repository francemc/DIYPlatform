using DIYPlatform.BL.Models;
using DIYPlatform.WebAPI.Security;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using DIYPlatform.WebAPI.Dtos;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;


namespace DIYPlatform.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AppDbContext _DbContext;

        public UserController(IConfiguration configuration, AppDbContext context)
        {
            _configuration = configuration;
            _DbContext = context;
        }

        [HttpPost("[action]")]
        public ActionResult<UserDto> Register([FromBody] UserDto userDto)
        {
            if (userDto == null)
            {
                return BadRequest("User data is required.");
            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var trimmedUsername = userDto.Username?.Trim();
            if (string.IsNullOrEmpty(trimmedUsername))
                return BadRequest("Username is required.");

            try
            {
                // Check if there is such a username in the database already
               
                if (_DbContext.Users.Any(x => x.Username.Equals(trimmedUsername)))
                    return BadRequest($"Username {trimmedUsername} already exists");

                // Hash the password
                var b64salt = PasswordHashProvider.GetSalt();
                var b64hash = PasswordHashProvider.GetHash(userDto.Password, b64salt);

                // Create user from DTO and hashed password
                var user = new User
                {
                 
                    Username = trimmedUsername,
                    PwdHash = b64hash,
                    PwdSalt = b64salt,
                    FirstName = userDto.FirstName,
                    LastName = userDto.LastName,
                    Email = userDto.Email,
                    Phone = userDto.Phone,
                };

                // Add user and save Changes to database
                _DbContext.Add(user);
                _DbContext.SaveChanges();

                // Update DTO Id to return it to the client
                userDto.Id = user.Id;

                return Ok(userDto);

            }
            catch (Exception ex)
            {
                return StatusCode(500, "An error occurred while registering the user :" +  ex.Message);
            }
        }

        [HttpPost("[action]")]
        public ActionResult Login([FromBody] UserLoginDto loginDto)
        {
            try
            {
                var genericLoginFail = "Incorrect username or password";

                // Try to get a user from database
                var existingUser = _DbContext.Users.Include(u => u.Role).FirstOrDefault(x => x.Username == loginDto.Username);
                if (existingUser == null)
                    return BadRequest(genericLoginFail);

                // Check is password hash matches
                var b64hash = PasswordHashProvider.GetHash(loginDto.Password, existingUser.PwdSalt);
                if (b64hash != existingUser.PwdHash)
                    return BadRequest(genericLoginFail);

                var secureKey = _configuration["JWT:SecureKey"];
                var serializedToken = JwtTokenProvider.CreateToken(secureKey, 120, loginDto.Username, existingUser.Role.Name);

                return Ok(serializedToken);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost("[action]")]
        [Authorize]
        public ActionResult<UserChangePasswordDto> ChangePassword(UserChangePasswordDto changePasswordDto)
        {
            try
            {
                // Check if there is such a username in the database already
                var trimmedUsername = changePasswordDto.Username.Trim();
                var existingUser = _DbContext.Users.FirstOrDefault(x => x.Username.Equals(trimmedUsername));
                if (existingUser == null)
                    return BadRequest($"Username {trimmedUsername} does not exist");

                // Hash the password
                existingUser.PwdSalt = PasswordHashProvider.GetSalt();
                existingUser.PwdHash = PasswordHashProvider.GetHash(changePasswordDto.Password, existingUser.PwdSalt);

                // Save changes to database
                _DbContext.SaveChanges();

                return Ok();

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost("[action]")]
        [Authorize(Roles = "Admin")]
        public ActionResult<UserDto> PromoteUser(UserPromoteDto promoteDto)
        {
            try
            {
                // Check if there is such a username in the database already
                var trimmedUsername = promoteDto.Username.Trim();
                var existingUser = _DbContext.Users.FirstOrDefault(x => x.Username.Equals(trimmedUsername));
                if (existingUser == null)
                    return BadRequest($"Username {trimmedUsername} does not exist");

                var adminRole = _DbContext.Roles.FirstOrDefault(x => x.Name == "Admin");

                // Update role
                existingUser.RoleId = adminRole.Id;

                // Save changes to database
                _DbContext.SaveChanges();

                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


    }
}

    

