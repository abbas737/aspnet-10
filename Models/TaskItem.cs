using System.Text.Json.Serialization;

namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // foreign key 

    public int ProjectId { get; set; }
    [JsonIgnore]
    // navigation property
    public Project Project { get; set; } = null!;
}

 public enum TaskStatus
{
    ToDo,
    InProgress,
    Done
}
