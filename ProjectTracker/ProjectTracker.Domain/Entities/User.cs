namespace ProjectTracker.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public List<TaskItem> TaskItems { get; set; } = [];
    }
}
