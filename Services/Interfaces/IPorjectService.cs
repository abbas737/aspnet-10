using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.Project_DTOs;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Models;

namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Services.Interfaces;

public interface IProjectService
{
    Task<IEnumerable<ProjectResponseDto>> GetAllAsync();
    Task<ProjectResponseDto?> GetByIdAsync(int id);
    Task<ProjectResponseDto> CreateAsync(CreateProjectDto createprojectDto);
    Task<ProjectResponseDto?> UpdateAsync(int id, UpdateProjectDto updateprojectDto);
    Task<bool> DeleteAsync(int id);
}
