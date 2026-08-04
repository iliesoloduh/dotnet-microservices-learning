namespace ProjectTracker.Application.Dtos
{
    public class CreateOrUpdateProjectDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
