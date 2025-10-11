using Library.Application.DTOs.Auth;
using Library.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Library.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrator")] 
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IActivityLogger _activityLogService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(
            IUserService userService,
            IActivityLogger activityLogService,
            ILogger<UsersController> logger)
        {
            _userService = userService;
            _activityLogService = activityLogService;
            _logger = logger;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userService.GetAllAsync();
            return Ok(users);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
                return NotFound();

            return Ok(user);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var user = await _userService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = user?.Id }, user);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string id, [FromBody] UpdateUserDto dto)
        {
            if (id != dto.Id)
                return BadRequest("User ID mismatch.");

            var success = await _userService.UpdateAsync(dto);
            if (!success)
                return NotFound();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var success = await _userService.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }


        [HttpPost("{id}/roles/{roleName}")]
        public async Task<IActionResult> AssignRole(string id, string roleName)
        {
            var success = await _userService.AssignRoleAsync(id, roleName);
            if (!success)
                return NotFound();

            return Ok(new { message = $"Role '{roleName}' assigned successfully." });
        }


        [HttpDelete("{id}/roles/{roleName}")]
        public async Task<IActionResult> RemoveRole(string id, string roleName)
        {
            var success = await _userService.RemoveRoleAsync(id, roleName);
            if (!success)
                return NotFound();

            return Ok(new { message = $"Role '{roleName}' removed successfully." });
        }


        [HttpGet("{id}/activities")]
        public async Task<IActionResult> GetUserActivities(string id)
        {
            var activities = await _activityLogService.GetByUserIdAsync(id);
            if (activities == null || !activities.Any())
                return NotFound(new { message = "No activity logs found for this user." });

            return Ok(activities);
        }
    }
}




