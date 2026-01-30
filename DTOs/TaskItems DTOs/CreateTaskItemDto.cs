namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.TaskItems_DTOs;

public class CreateTaskItemDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    
    public int ProjectId { get; set; }
}
