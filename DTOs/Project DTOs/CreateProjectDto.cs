namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.Project_DTOs;

/// <summary>
/// DTO for create project 
/// Use in POST requests
/// </summary>

public class CreateProjectDto
{
    /// <summary>
    /// Project name 
    /// </summary>
    /// <example>My new project </example>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Project Description 
    /// </summary>
    /// <example>My Description for my project </example>
    public string Description { get; set; } = string.Empty;
}
