using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SimpleTaskManagment.BLL.DTOs.User;
using SimpleTaskManagment.BLL.Services.User;

namespace SimpleTaskManagment.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class UserController: ControllerBase
    {
        private readonly GetAllUsersService _getAllUsersService;
        private readonly CreateUserService _createUserService;
        private readonly DeleteUserService _deleteUserService;
        private readonly GetProfileService _getProfileService;

        public UserController(
            GetAllUsersService getAllUsersService,
            CreateUserService createUserService,
            DeleteUserService deleteUserService,
            GetProfileService getProfileService)
        {
            _getAllUsersService = getAllUsersService;
            _createUserService = createUserService;
            _deleteUserService = deleteUserService;
            _getProfileService = getProfileService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _getAllUsersService.ExecuteAsync();

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            var result = await _createUserService.ExecuteAsync(request);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return Ok(result.Value);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _deleteUserService.ExecuteAsync(id);

            if (result.IsFailed)
                return BadRequest(result.Errors);

            return NoContent();
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<IActionResult> GetProfile()
        {
            var userId = Guid.Parse(User.FindFirst("id").Value);

            var result = await _getProfileService.ExecuteAsync(userId);

            if (result.IsFailed)
                return NotFound(result.Errors);

            return Ok(result.Value);
        }
    }
}
