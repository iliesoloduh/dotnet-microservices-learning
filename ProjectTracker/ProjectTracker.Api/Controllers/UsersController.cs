using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProjectTracker.Application.Commands.Users;
using ProjectTracker.Application.Common.Models;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Queries.Users;

namespace ProjectTracker.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<PagedResult<ViewUserDto>>> GetAllUsers(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetAllUsersQuery(pageNumber, pageSize), cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ViewUserDto>> GetUserById(int id, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new GetUserByIdQuery(id), cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost]
        public async Task<ActionResult<ViewUserDto>> CreateUser(CreateOrUpdateUserDto dto, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new CreateUserCommand(dto), cancellationToken);

            return result.IsSuccess
                ? CreatedAtAction(nameof(GetUserById), new { id = result.Value!.Id }, result.Value)
                : BadRequest(result.Error);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, CreateOrUpdateUserDto dto, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new UpdateUserCommand(id, dto), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id, CancellationToken cancellationToken = default)
        {
            var result = await sender.Send(new DeleteUserCommand(id), cancellationToken);
            return result.IsSuccess ? NoContent() : NotFound(result.Error);
        }
    }
}
