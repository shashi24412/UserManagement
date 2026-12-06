using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using FileManagementBusiness;
using Microsoft.AspNetCore.Authorization;

namespace MyLapAPI
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserManager _UserManager;
        public UserController(IUserManager userManager)
        {
            _UserManager = userManager;
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] UserViewModel viewModel)
        {
            var result = await _UserManager.Login(viewModel).ConfigureAwait(false);
            return await Task.FromResult(Ok(result));
        }
        [HttpPost("GetUserDetails")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserDetails(UserFilters viewModel)
        {
            var result = await _UserManager.GetUserDetails(viewModel).ConfigureAwait(false);
            return await Task.FromResult(Ok(result));
        }
        [HttpPost("Register")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Register(UserViewModel viewModel)
        {
            var result = await _UserManager.Register(viewModel).ConfigureAwait(false);
            return await Task.FromResult(Ok(result));
        }

        [HttpGet("Test")]
        // [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Test()
        {
            return await Task.FromResult(Ok("CI/CD Pipeline Test successful"));
        }
    }
}