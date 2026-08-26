using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.DTOs.Admin;
using TaskManagement.API.Entities;
using TaskManagement.API.Interfaces;

namespace TaskManagement.API.Services;

public class AdminService : IAdminService
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;

    public AdminService(ApplicationDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<User>();
    }

    public async Task<UserResponse> CreateUserAsync(
        CreateUserRequest request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (existingUser != null)
        {
            throw new InvalidOperationException(
                "Email already exists.");
        }

        var employeeRole = await _context.Roles
            .FirstOrDefaultAsync(r =>
                r.Name == "Employee" &&
                r.IsActive);

        if (employeeRole == null)
        {
            throw new InvalidOperationException(
                "Employee role not found.");
        }

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            IsActive = true,
            CreatedDate = DateTime.UtcNow
        };

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.Password);

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        var userRole = new UserRole
        {
            UserId = user.Id,
            RoleId = employeeRole.Id
        };

        _context.UserRoles.Add(userRole);

        await _context.SaveChangesAsync();

        return await GetUserResponseAsync(user.Id);
    }


    public async Task<List<UserResponse>> GetUsersAsync()
    {
        var users = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .OrderBy(u => u.Id)
            .ToListAsync();

        return users.Select(u => new UserResponse
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email,
            IsActive = u.IsActive,

            Roles = u.UserRoles
                .Where(ur => ur.Role.IsActive)
                .Select(ur => ur.Role.Name)
                .ToList(),

            CreatedDate = u.CreatedDate

        }).ToList();
    }


    public async Task<List<RoleResponse>> GetRolesAsync()
    {
        return await _context.Roles
            .Where(r => r.IsActive)
            .OrderBy(r => r.Id)
            .Select(r => new RoleResponse
            {
                Id = r.Id,
                Name = r.Name,
                IsActive = r.IsActive

            })
            .ToListAsync();
    }

    public async Task AssignRoleAsync(
        int userId,
        int roleId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            throw new KeyNotFoundException(
                "User not found.");
        }

        var role = await _context.Roles
            .FirstOrDefaultAsync(r =>
                r.Id == roleId &&
                r.IsActive);

        if (role == null)
        {
            throw new KeyNotFoundException(
                "Role not found.");
        }

        var existingUserRole = await _context.UserRoles
            .FirstOrDefaultAsync(ur =>
                ur.UserId == userId &&
                ur.RoleId == roleId);

        if (existingUserRole != null)
        {
            throw new InvalidOperationException(
                "User already has this role.");
        }

        var userRole = new UserRole
        {
            UserId = userId,
            RoleId = roleId
        };

        _context.UserRoles.Add(userRole);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserStatusAsync(
        int userId,
        bool isActive)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
        {
            throw new KeyNotFoundException(
                "User not found.");
        }

        user.IsActive = isActive;

        user.UpdatedDate = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }


    private async Task<UserResponse> GetUserResponseAsync(
        int userId)
    {
        var user = await _context.Users
            .Include(u => u.UserRoles)
                .ThenInclude(ur => ur.Role)
            .FirstAsync(u => u.Id == userId);

        return new UserResponse
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            IsActive = user.IsActive,

            Roles = user.UserRoles
                .Where(ur => ur.Role.IsActive)
                .Select(ur => ur.Role.Name)
                .ToList(),

            CreatedDate = user.CreatedDate
        };
    }
}