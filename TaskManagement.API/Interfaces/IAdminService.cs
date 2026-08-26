using TaskManagement.API.DTOs.Admin;

namespace TaskManagement.API.Interfaces;

public interface IAdminService
{
    Task<UserResponse> CreateUserAsync(CreateUserRequest request);

    Task<List<UserResponse>> GetUsersAsync();

    Task<List<RoleResponse>> GetRolesAsync();

    Task AssignRoleAsync(int userId, int roleId);

    Task UpdateUserStatusAsync(int userId, bool isActive);
}