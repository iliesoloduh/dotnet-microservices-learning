using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Application.Dtos
{
    public class ViewTaskItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskItemStatus Status { get; set; }
        public int Priority { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProjectId { get; set; }
        public int? AssigneeId { get; set; }
    }
}
