using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Lab06_Avilcape.Services;

namespace Lab06_Avilcape.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _service;

        public ProfileController(IProfileService service)
        {
            _service = service;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            var username = User.Identity?.Name;

            if (username == null)
                return Unauthorized();

            var user = await _service.GetProfile(username);

            if (user == null)
                return NotFound();

            return Ok(new
            {
                user.Username,
                user.Role
            });
        }
    }
}