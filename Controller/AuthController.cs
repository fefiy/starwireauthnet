using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using starwireAuth.Entities;

namespace starwireAuth.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required");

            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,
                FirstName = request.FirstName,
                LastName = request.LastName,
                TenantId = request.TenantId
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok("User registered successfully");
        }

        [HttpPost("login")] 
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (request == null)
                return BadRequest("Request body is required");

            var result = await _signInManager.PasswordSignInAsync(
                request.Email,
                request.Password,
                isPersistent: true,
                lockoutOnFailure: false);

            if (!result.Succeeded)
                return Unauthorized("Invalid email or password");

            var user = await _userManager.FindByEmailAsync(request.Email);
            
            return Ok(new 
            {
                Message = "Logged in successfully",
                UserId = user?.Id,
                Email = user?.Email,
                FirstName = user?.FirstName,
                LastName = user?.LastName
            });
        }
    }

    public record RegisterRequest(
        string Email,
        string Password,
        string? FirstName,
        string? LastName,
        Guid TenantId
    );

    public record LoginRequest(string Email, string Password);
}