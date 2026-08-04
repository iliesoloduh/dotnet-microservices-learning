using ProjectTracker.Domain.Common;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Domain.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public TaskItemStatus Status { get; set; }
        public int Priority { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public int ProjectId { get; set; }
        public Project Project { get; set; } = null!;
        public int? AssigneeId { get; set; }
        public User? Assignee { get; set; }

        public Result ChangeStatus(TaskItemStatus newStatus)
        {
            var isValid = (Status, newStatus) switch
            {
                (TaskItemStatus.ToDo, TaskItemStatus.InProgress) => true,
                (TaskItemStatus.InProgress, TaskItemStatus.Done) => true,
                (TaskItemStatus.InProgress, TaskItemStatus.ToDo) => true,
                _ => false
            };

            if (!isValid)
                return Result.Failure($"Cannot change status from {Status} to {newStatus}.");

            Status = newStatus;
            return Result.Success();
        }
    }
}
