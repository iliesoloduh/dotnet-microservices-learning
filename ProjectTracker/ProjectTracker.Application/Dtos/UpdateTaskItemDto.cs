namespace ProjectTracker.Application.Dtos
{
    public class UpdateTaskItemDto
    {
        public required string Title { get; set; }
        public string? Description { get; set; }
        public int Priority { get; set; }
        public DateTime DueDate { get; set; }
    }
}
