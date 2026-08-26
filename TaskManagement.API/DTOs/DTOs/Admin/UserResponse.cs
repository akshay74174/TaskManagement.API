namespace TaskManagement.API.DTOs.Admin;

public class UserResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public List<string> Roles { get; set; } = new();

    public DateTime CreatedDate { get; set; }
}