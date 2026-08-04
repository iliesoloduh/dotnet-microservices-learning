using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Mappings
{
    public static class ProjectMappings
    {
        public static ViewProjectDto ToDto(this Project project) => new()
        {
            Id = project.Id,
            Name = project.Name,
            Description = project.Description,
            CreatedAt = project.CreatedAt
        };

        public static Project ToEntity(this CreateOrUpdateProjectDto dto) => new()
        {
            Name = dto.Name,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow
        };
    }
}
