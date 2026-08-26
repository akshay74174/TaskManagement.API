using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.DTOs.Tasks;

public class UpdateTaskRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Priority { get; set; } = string.Empty;

    [Required]
    public string Status { get; set; } = string.Empty;

    [Required]
    [Range(1, int.MaxValue)]
    public int AssignedUserId { get; set; }
}