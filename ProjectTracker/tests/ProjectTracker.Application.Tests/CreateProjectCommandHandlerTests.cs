using AutoFixture;
using AutoFixture.AutoMoq;
using Microsoft.Extensions.Logging;
using Moq;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Commands.Projects;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Tests
{
    public class CreateProjectCommandHandlerTests
    {
        //This line is what teaches the fixture "when you need to produce an interface type,
        //generate a Moq mock instead of throwing 'can't instantiate an interface.'"
        private readonly IFixture _fixture = new Fixture().Customize(new AutoMoqCustomization());

        #region Using Plain Moq

        [Fact]
        public async Task Handle_ValidDto_ReturnsSuccessResultWithMappedDto()
        {
            // Arrange
            var repoMock = new Mock<IProjectRepository>();
            var loggerMock = new Mock<ILogger<CreateProjectCommand>>();
            var handler = new CreateProjectCommandHandler(repoMock.Object, loggerMock.Object);

            var command = new CreateProjectCommand(new CreateOrUpdateProjectDto
            {
                Name = "Test Project",
                Description = "Test Description"
            });

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal("Test Project", result.Value!.Name);
        }

        #endregion

        #region Combine AutoFixture with Moq, Freeze() + AutoMoqCustomization

        [Fact]
        public async Task Handle_ValidDto_ReturnsSuccessResultWithMappedDto_WithAutoFixture()
        {
            // Arrange
            var repoMock = _fixture.Freeze<Mock<IProjectRepository>>();
            var handler = _fixture.Create<CreateProjectCommandHandler>();
            var command = _fixture.Create<CreateProjectCommand>();

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(command.Dto.Name, result.Value!.Name);
        }

        #endregion

        #region Using Verify() .. proving an interaction actually happened

        [Fact]
        public async Task Handle_ValidDto_ReturnsSuccessResultWithMappedDto_UsingVerify()
        {
            // Arrange
            var repoMock = _fixture.Freeze<Mock<IProjectRepository>>();
            var handler = _fixture.Create<CreateProjectCommandHandler>();
            var command = _fixture.Create<CreateProjectCommand>();

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(command.Dto.Name, result.Value!.Name);

            repoMock.Verify(r => r.AddAsync(It.IsAny<Project>(), It.IsAny<CancellationToken>()), Times.Once);
            repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        #endregion
        }
}
