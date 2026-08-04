using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Mappings
{
    public static class UserMappings
    {
        public static ViewUserDto ToDto(this User user) => new()
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email
        };

        public static User ToEntity(this CreateOrUpdateUserDto dto) => new()
        {
            Name = dto.Name,
            Email = dto.Email
        };
    }
}
