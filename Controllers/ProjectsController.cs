using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Common;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.Project_DTOs;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Controllers;

[Route("api/[controller]")]
[ApiController]


public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projectService;


    public ProjectsController(IProjectService projectService)
    {
        _projectService = projectService;
    }

    /// <summary>
    /// Creates a new project
    /// </summary>
    /// <param name="createprojectDto">The payload used to create project</param>
    /// <returns>The created project wrapped in ProjectResponseDto</returns>
    /// <response code="201">The project was successfully created</response>
    /// <response code="400">The request body is invalid </response>

    [HttpPost("{Id}")]
    public async Task<ActionResult<ApiResponse<ProjectResponseDto>>> Create([FromBody] CreateProjectDto createprojectDto)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var createdProject = await _projectService.CreateAsync(createprojectDto);

        return CreatedAtAction(nameof(GetById), new { id = createdProject.Id }, 
             ApiResponse<ProjectResponseDto>.successResponse(createdProject, "Project Created successfully"));
    }

    /// <summary>
    /// Retrives a project by its identificator
    /// </summary>
    /// <param name="id">The project identifier</param>
    /// <returns>The project details</returns>
    /// <response code="200">The project was found and returned</response>
    /// <response code="400">A project with span </response>
    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ProjectResponseDto>>> GetById(int id)
    {
        var project = await _projectService.GetByIdAsync(id);
        if (project is null) return NotFound($"Project whit Id {id} not found");
        return Ok( ApiResponse<ProjectResponseDto>.successResponse(project));

    }

    [HttpGet]
    public async Task<ActionResult<ProjectResponseDto>> GetAll()
    {
        var projects = await _projectService.GetAllAsync();

        return Ok(projects);

    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProjectResponseDto>> Update(int id,[FromBody] UpdateProjectDto  updateprojectDto)
    {
        if(!ModelState.IsValid ) 
            return BadRequest(ModelState);

        var updatedProject = await _projectService.UpdateAsync(id, updateprojectDto);

        if (updatedProject is null) 
            return NotFound($"Project with ID {id} not found");

        return Ok(updatedProject);
    }
    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        var Isdeleted = await _projectService.DeleteAsync(id);

        if(!Isdeleted) return NotFound($"Project with ID {id} not found");
        return NoContent();
    }
}
