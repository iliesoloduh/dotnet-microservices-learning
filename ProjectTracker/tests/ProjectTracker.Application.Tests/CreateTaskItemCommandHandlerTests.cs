using AutoFixture.Xunit2;
using Moq;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Commands.TaskItems;
using ProjectTracker.Application.Dtos;
using ProjectTracker.Application.Tests.TestSupport;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Tests
{
    public class CreateTaskItemCommandHandlerTests
    {
        [Theory, AutoMoqData]
        public async Task Handle_ProjectDoesNotExist_ReturnsFailure(
            [Frozen] Mock<IProjectRepository> projectRepoMock,
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            CreateTaskItemCommandHandler handler,
            CreateTaskItemDto dto)
        {
            // Arrange
            projectRepoMock
                .Setup(r => r.ExistsAsync(dto.ProjectId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            var result = await handler.Handle(new CreateTaskItemCommand(dto), CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Project not found.", result.Error);

            taskItemRepoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory, AutoMoqData]
        public async Task Handle_AssigneeDoesNotExist_ReturnsFailure(
            [Frozen] Mock<IProjectRepository> projectRepoMock,
            [Frozen] Mock<IUserRepository> userRepoMock,
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            CreateTaskItemCommandHandler handler)
        {
            // Arrange
            var dto = new CreateTaskItemDto
            {
                Title = "Test task",
                Priority = 1,
                DueDate = DateTime.UtcNow.AddDays(1),
                ProjectId = 1,
                AssigneeId = 99
            };

            projectRepoMock.Setup(r => r.ExistsAsync(dto.ProjectId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
            userRepoMock.Setup(r => r.ExistsAsync(dto.AssigneeId!.Value, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            // Act
            var result = await handler.Handle(new CreateTaskItemCommand(dto), CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Assignee not found.", result.Error);

            taskItemRepoMock.Verify(r => r.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
