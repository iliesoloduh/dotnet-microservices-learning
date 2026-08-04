namespace ProjectTracker.Application.Dtos
{
    public class CreateTaskItemDto
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public int Priority { get; set; }
        public DateTime DueDate { get; set; }
        public int ProjectId { get; set; }
        public int? AssigneeId { get; set; }
    }
}
