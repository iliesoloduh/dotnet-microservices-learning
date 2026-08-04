using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Application.Commands.TaskItems;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Queries.TaskItems;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskItemsController(ISender sender) : ControllerBase
    {
        [HttpGet("by-project/{projectId}")]
        public async Task<ActionResult<PagedResult<ViewTaskItemDto>>> GetProjectTasks(int projectId, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetProjectTasksQuery(projectId, pageNumber, pageSize), cancellationToken);
            return Ok(result);
        }

        [HttpGet("by-user/{userId}")]
        public async Task<ActionResult<PagedResult<ViewTaskItemDto>>> GetUserTasks(int userId, int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetUserTasksQuery(userId, pageNumber, pageSize), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ViewTaskItemDto>> GetTaskById(int id, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetTaskByIdQuery(id), cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost]
        public async Task<ActionResult<ViewTaskItemDto>> CreateTask(CreateTaskItemDto dto, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new CreateTaskItemCommand(dto), cancellationToken);

            return result.IsSuccess
                ? CreatedAtAction(nameof(GetTaskById), new { id = result.Value!.Id }, result.Value)
                : BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, UpdateTaskItemDto dto, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new UpdateTaskItemCommand(id, dto), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateTaskStatus(int id, TaskItemStatus newStatus, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new UpdateTaskItemStatusCommand(id, newStatus), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [HttpPatch("{id}/assignee")]
        public async Task<IActionResult> AssignTask(int id, int? userId, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new AssignTaskItemCommand(id, userId), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new DeleteTaskItemCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }
    }
}
