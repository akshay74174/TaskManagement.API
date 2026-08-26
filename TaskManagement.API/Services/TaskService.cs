using Microsoft.EntityFrameworkCore;
using TaskManagement.API.Data;
using TaskManagement.API.DTOs.Tasks;
using TaskManagement.API.Entities;
using TaskManagement.API.Interfaces;

namespace TaskManagement.API.Services;

public class TaskService : ITaskService
{
    private readonly ApplicationDbContext _context;

    public TaskService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TaskResponse> CreateAsync(
        CreateTaskRequest request)
    {
        var assignedUser = await _context.Users
            .FirstOrDefaultAsync(u =>
                u.Id == request.AssignedUserId &&
                u.IsActive);

        if (assignedUser == null)
        {
            throw new InvalidOperationException(
                "Assigned user does not exist or is inactive.");
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = "Pending",
            AssignedUserId = request.AssignedUserId,
            CreatedDate = DateTime.UtcNow
        };

        _context.Tasks.Add(task);

        await _context.SaveChangesAsync();

        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            AssignedUserId = task.AssignedUserId,
            AssignedUserName = assignedUser.Name,
            CreatedDate = task.CreatedDate
        };
    }

    public async Task<PagedTaskResponse> GetAllAsync(
     TaskQueryRequest request,
     int currentUserId,
     bool isAdmin)
    {
        var query = _context.Tasks
            .AsNoTracking()
            .Include(t => t.AssignedUser)
            .AsQueryable();

        if (!isAdmin)
        {
            query = query.Where(t =>
                t.AssignedUserId == currentUserId);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var search = request.Search.Trim();

            query = query.Where(t =>
                t.Title.Contains(search) ||
                t.Description.Contains(search));
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(t =>
                t.Status == request.Status);
        }

        if (!string.IsNullOrWhiteSpace(request.Priority))
        {
            query = query.Where(t =>
                t.Priority == request.Priority);
        }

        if (request.AssignedUserId.HasValue)
        {
            query = query.Where(t =>
                t.AssignedUserId == request.AssignedUserId.Value);
        }

        var page = request.Page < 1
            ? 1
            : request.Page;

        var pageSize = request.PageSize < 1
            ? 10
            : request.PageSize;

        if (pageSize > 100)
        {
            pageSize = 100;
        }

   
        var totalRecords = await query.CountAsync();

        var totalPages = (int)Math.Ceiling(
            totalRecords / (double)pageSize);

        var tasks = await query
            .OrderByDescending(t => t.CreatedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TaskResponse
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Priority = t.Priority,
                Status = t.Status,
                AssignedUserId = t.AssignedUserId,
                AssignedUserName = t.AssignedUser.Name,
                CreatedDate = t.CreatedDate
            })
            .ToListAsync();

        return new PagedTaskResponse
        {
            Items = tasks,
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages
        };
    }

    public async Task<TaskResponse> GetByIdAsync(
        int id,
        int currentUserId,
        bool isAdmin)
    {
        var task = await _context.Tasks
            .AsNoTracking()
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            throw new KeyNotFoundException(
                "Task not found.");
        }

        if (!isAdmin && task.AssignedUserId != currentUserId)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to view this task.");
        }

        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            AssignedUserId = task.AssignedUserId,
            AssignedUserName = task.AssignedUser.Name,
            CreatedDate = task.CreatedDate
        };
    }

    public async Task<TaskResponse> UpdateAsync(
        int id,
        UpdateTaskRequest request,
        int currentUserId,
        bool isAdmin)
    {
        var task = await _context.Tasks
            .Include(t => t.AssignedUser)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            throw new KeyNotFoundException(
                "Task not found.");
        }

        if (!isAdmin && task.AssignedUserId != currentUserId)
        {
            throw new UnauthorizedAccessException(
                "You are not authorized to update this task.");
        }

        if (isAdmin)
        {
            var assignedUser = await _context.Users
                .FirstOrDefaultAsync(u =>
                    u.Id == request.AssignedUserId &&
                    u.IsActive);

            if (assignedUser == null)
            {
                throw new InvalidOperationException(
                    "Assigned user does not exist or is inactive.");
            }

            task.Title = request.Title;
            task.Description = request.Description;
            task.Priority = request.Priority;
            task.Status = request.Status;
            task.AssignedUserId = request.AssignedUserId;
        }
        else
        {
            // Employee can update only status
            task.Status = request.Status;
        }

        await _context.SaveChangesAsync();

        await _context.Entry(task)
            .Reference(t => t.AssignedUser)
            .LoadAsync();

        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Priority = task.Priority,
            Status = task.Status,
            AssignedUserId = task.AssignedUserId,
            AssignedUserName = task.AssignedUser.Name,
            CreatedDate = task.CreatedDate
        };
    }

    public async Task DeleteAsync(int id)
    {
        var task = await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task == null)
        {
            throw new KeyNotFoundException(
                "Task not found.");
        }

        _context.Tasks.Remove(task);

        await _context.SaveChangesAsync();
    }
}