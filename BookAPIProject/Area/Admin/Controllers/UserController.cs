using BookAPIProject.Models;
using BookAPIProject.Utilites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookAPIProject.Area.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[controller]/[area]")]
    [ApiController]
    [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]

    public class UserController : ControllerBase
    {
       
           

            private readonly UserManager<ApplicationUser> _userManager;


            public UserController(
                UserManager<ApplicationUser> userManager)
                
            {
                _userManager = userManager;
            }

        [HttpGet]
        public IActionResult Get(CancellationToken cancellationToken)
        {
            var users = _userManager.Users.AsNoTracking().AsQueryable();

            return Ok(users.AsEnumerable());
        }


        [HttpPut("{id}")]

        public async Task<IActionResult> LockUnLock(string id)
        {
            var user = await _userManager.FindByIdAsync(id);

            if (user is null) return NotFound();

           
           
                user.LockoutEnabled = !user.LockoutEnabled;

                if (!user.LockoutEnabled)
                    user.LockoutEnd = DateTime.UtcNow.AddMonths(1);
                else
                    user.LockoutEnd = null;

                await _userManager.UpdateAsync(user);
            

            return NoContent();
        }


    }
}
