using BookAPIProject.DTOs.Request;
using BookAPIProject.DTOs.Response;
using BookAPIProject.Models;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookAPIProject.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {

        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> GetInfo()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null) return NotFound();

            //var userRequest = new ApplicationUserVM()
            //{
            //    Address = user.Address,
            //    Email = user.Email!,
            //    Name = user.Name,
            //    PhoneNumber = user.PhoneNumber
            //};

            var userResponse = user.Adapt<ApplicationUserResponse>();

            return Ok(userResponse);
        }

        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(ApplicationUserRequest userRequest)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null) return NotFound();

            user.Name = userRequest.Name;
            user.PhoneNumber = userRequest.PhoneNumber;
            user.Address = userRequest.Address;

            //var adabtedUser = userRequest.Adapt<ApplicationUser>();

            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                success_notifaction = "Update Profile"
            });
        }

        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(ApplicationUserRequest userRequest)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user is null) return NotFound();

            if (userRequest.CurrentPassword is null || userRequest.NewPassword is null)
                return NotFound();

            var result = await _userManager.ChangePasswordAsync(user, userRequest.CurrentPassword, userRequest.NewPassword);

            if (!result.Succeeded)
                return BadRequest(result.Errors);
            else
                return Ok(new
                {
                    success_notifaction = "Update Password Profile"
                });
        }

    }
}
