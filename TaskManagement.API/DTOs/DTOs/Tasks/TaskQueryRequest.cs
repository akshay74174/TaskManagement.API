using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.DTOs.Tasks;

public class TaskQueryRequest
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;

    public string? Search { get; set; }

    public string? Status { get; set; }

    public string? Priority { get; set; }

    [Range(1, int.MaxValue)]
    public int? AssignedUserId { get; set; }
}