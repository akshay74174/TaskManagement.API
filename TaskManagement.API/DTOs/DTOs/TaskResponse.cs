namespace TaskManagement.API.DTOs.Tasks;

public class TaskResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int AssignedUserId { get; set; }

    public string AssignedUserName { get; set; } = string.Empty;

    public DateTime CreatedDate { get; set; }
}