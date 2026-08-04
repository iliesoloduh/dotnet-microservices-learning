using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Application.Mappings
{
    public static class TaskItemMappings
    {
        public static ViewTaskItemDto ToDto(this TaskItem taskItem) => new()
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            Priority = taskItem.Priority,
            Status = taskItem.Status,
            DueDate = taskItem.DueDate,
            CreatedAt = taskItem.CreatedAt,
            ProjectId = taskItem.ProjectId,
            AssigneeId = taskItem.AssigneeId
        };

        public static TaskItem ToEntity(this CreateTaskItemDto dto) => new()
        {
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            AssigneeId = dto.AssigneeId,
            CreatedAt = DateTime.UtcNow,
            Status = TaskItemStatus.ToDo
        };
    }
}
