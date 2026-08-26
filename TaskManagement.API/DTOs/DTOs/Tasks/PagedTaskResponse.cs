namespace TaskManagement.API.DTOs.Tasks;

public class PagedTaskResponse
{
    public List<TaskResponse> Items { get; set; } = new();

    public int Page { get; set; }

    public int PageSize { get; set; }

    public int TotalRecords { get; set; }

    public int TotalPages { get; set; }
}