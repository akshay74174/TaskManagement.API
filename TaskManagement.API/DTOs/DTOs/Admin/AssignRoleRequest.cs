using System.ComponentModel.DataAnnotations;

namespace TaskManagement.API.DTOs.Admin;

public class AssignRoleRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int RoleId { get; set; }
}