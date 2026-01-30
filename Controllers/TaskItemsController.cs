using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.DTOs.TaskItems_DTOs;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Models;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Services;
using ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ASP.NET_10_TaskFlow_Pagination_Filtering_Ordering.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemsController : ControllerBase
    {
        private readonly ITaskItemService _taskItemService;

        public TaskItemsController(ITaskItemService taskItemService)
        {
            _taskItemService = taskItemService;
        }

        [HttpGet]
        public async Task<ActionResult<TaskItemResponseDto>> GetAll()
        {
            var taskItems = await _taskItemService.GetAllAsync();

            return Ok(taskItems);

        }

        [HttpPost]
        public async Task<ActionResult<TaskItemResponseDto>> Create([FromBody] CreateTaskItemDto createTaskItem)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var createdTask = await _taskItemService.CreateAsync(createTaskItem);

                return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]   
        public async Task<ActionResult<TaskItemResponseDto>> GetById(int id)
        {
            var taskItem = await _taskItemService.GetByIdAsync(id);
            if (taskItem is null) return NotFound($"Project whit Id {id} not found");
            return Ok(taskItem);

        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var Isdeleted = await _taskItemService.DeleteAsync(id);

            if (!Isdeleted) return NotFound($"Project with ID {id} not found");
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskItemResponseDto>> Update(int id, [FromBody] UpdateTaskItemDto updateTaskItem)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var updatedtaskItem = await _taskItemService.UpdateAsync(id, updateTaskItem);

            if (updatedtaskItem is null) return NotFound($"Project with ID {id} not found");

            return Ok(updatedtaskItem);
        }
        

        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<TaskItemResponseDto>>> GetByProjectId(int projectId)
        {
            var taskItems = await _taskItemService.GetByProjectIdAsync(projectId);
            return Ok(taskItems);
             
        }
    }
}
