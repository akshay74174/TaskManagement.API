using TaskManagement.API.DTOs.Tasks;

namespace TaskManagement.API.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(CreateTaskRequest request);

    Task<PagedTaskResponse> GetAllAsync(
     TaskQueryRequest request,
     int currentUserId,
     bool isAdmin);

    Task<TaskResponse> GetByIdAsync(
        int id,
        int currentUserId,
        bool isAdmin);

    Task<TaskResponse> UpdateAsync(
        int id,
        UpdateTaskRequest request,
        int currentUserId,
        bool isAdmin);

    Task DeleteAsync(int id);
}