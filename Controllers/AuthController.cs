using Microsoft.AspNetCore.Identity;
using AuthEmailDemo.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace AuthEmailDemo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IEmailSendAsync _emailSendAsync;
        private readonly UserManager<IdentityUser> _userManager;

        
        /// <summary>
        /// Constructor for AuthController.
        /// </summary>
        /// <param name="emailSendAsync">IEmailSendAsync service.</param>
        /// <param name="userManager">UserManager for IdentityUser.</param>
        public AuthController(IEmailSendAsync emailSendAsync, UserManager<IdentityUser> userManager)
        {
            _emailSendAsync = emailSendAsync;
            _userManager = userManager;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterModel modelReg)
        {
            var user = new IdentityUser
            {
                UserName = modelReg.email,
                Email = modelReg.email
            };

            var result = await _userManager.CreateAsync(user, modelReg.password);

            if (result.Succeeded)
            {
                var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

                //var confirmLink = Url.Action("ConfirmEmail", "Auth", new {  }, Request.Scheme);
                var confirmLink = Url.Action("ConfirmEmail", "Auth", new { userId = user.Id, code = token }, Request.Scheme);

                await _emailSendAsync.SendAsync(user.Email, 
                "Confirm your email", $"Please confirm your account by clicking this link: <a href='{confirmLink}'>link</a>");

                return Ok("Registration successful! Please check your email to confirm your account.");
            }
            return BadRequest(result.Errors);
        }

        [HttpGet("confirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string userId, string code)
        {
            if(userId == null || code == null)
            {
                return BadRequest("User ID and code are required");
            }

            var user = await _userManager.FindByIdAsync(userId);
            if(user == null)
            {
                return  NotFound("User not found");
            }

            var result = await _userManager.ConfirmEmailAsync(user, code);
            if(result.Succeeded)
            {
                return Ok("Email confirmed successfully!");
            }
            return BadRequest(result.Errors);
            
        }
    }
}

public record RegisterModel(string email, string password);