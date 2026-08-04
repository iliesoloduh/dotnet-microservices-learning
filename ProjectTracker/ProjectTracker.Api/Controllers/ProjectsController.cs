using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Application.Commands.Projects;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Queries.Projects;

namespace ProjectTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<ViewProjectDto>>> GetAllProjects(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetAllProjectsQuery(pageNumber, pageSize), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ViewProjectDto>> GetProjectById(int id, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetProjectByIdQuery(id), cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost]
        public async Task<ActionResult<ViewProjectDto>> CreateProject(CreateOrUpdateProjectDto dto, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new CreateProjectCommand(dto), cancellationToken);

            return result.IsSuccess
                ? CreatedAtAction(nameof(GetProjectById), new { id = result.Value!.Id }, result.Value )
                : BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProject(int id, CreateOrUpdateProjectDto dto, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new UpdateProjectCommand(id, dto), cancellationToken);
            return  result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProject(int id, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new DeleteProjectCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }
    }
}
