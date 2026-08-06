using FluentValidation.TestHelper;
using ProjectTracker.Application.Commands.Projects;
using ProjectTracker.Application.Dtos;

namespace ProjectTracker.Application.Tests
{
    public class CreateProjectCommandValidatorTests
    {
        private readonly CreateProjectCommandValidator _validator = new();

        [Fact]
        public void Name_Empty_HasValidationError()
        {
            // Arrange
            var command = new CreateProjectCommand(new CreateOrUpdateProjectDto { Name = "", Description = null });

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldHaveValidationErrorFor(x => x.Dto.Name);
        }

        [Fact]
        public void Name_Valid_HasNoValidationError()
        {
            // Arrange
            var command = new CreateProjectCommand(new CreateOrUpdateProjectDto { Name = "Valid Name", Description = null });

            // Act
            var result = _validator.TestValidate(command);
            
            // Assert 
            result.ShouldNotHaveValidationErrorFor(x => x.Dto.Name);
        }

        [Theory]
        [InlineData(200, false)] // exactly at the limit — still valid
        [InlineData(201, true)]  // one over — invalid
        public void Name_Length_BoundaryBehavior(int length, bool expectError)
        {
            // Arrange
            var command = new CreateProjectCommand(new CreateOrUpdateProjectDto
            {
                Name = new string('a', length),
                Description = null
            });

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            if (expectError)
                result.ShouldHaveValidationErrorFor(x => x.Dto.Name);
            else
                result.ShouldNotHaveValidationErrorFor(x => x.Dto.Name);
        }
    }
}
