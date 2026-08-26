namespace TaskManagement.API.Entities;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Priority { get; set; } = string.Empty;

    public string Status { get; set; } = string.Empty;

    public int AssignedUserId { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    public User AssignedUser { get; set; } = null!;
}