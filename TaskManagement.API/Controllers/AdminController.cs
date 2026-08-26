using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.API.DTOs.Admin;
using TaskManagement.API.Interfaces;

namespace TaskManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;

    public AdminController(IAdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _adminService.GetUsersAsync();

        return Ok(users);
    }


    [HttpPost("users")]
    public async Task<IActionResult> CreateUser(
        CreateUserRequest request)
    {
        var user = await _adminService.CreateUserAsync(request);

        return Ok(user);
    }


    [HttpGet("roles")]
    public async Task<IActionResult> GetRoles()
    {
        var roles = await _adminService.GetRolesAsync();

        return Ok(roles);
    }



    [HttpPost("users/{userId}/roles")]
    public async Task<IActionResult> AssignRole(
        int userId,
        AssignRoleRequest request)
    {
        await _adminService.AssignRoleAsync(
            userId,
            request.RoleId);

        return Ok(new
        {
            message = "Role assigned successfully."
        });
    }


    [HttpPut("users/{userId}/status")]
    public async Task<IActionResult> UpdateUserStatus(
        int userId,
        UpdateUserStatusRequest request)
    {
        await _adminService.UpdateUserStatusAsync(
            userId,
            request.IsActive);

        return Ok(new
        {
            message = request.IsActive
                ? "User activated successfully."
                : "User deactivated successfully."
        });
    }
}