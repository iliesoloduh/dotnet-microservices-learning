using AutoFixture.Xunit2;
using Moq;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Commands.TaskItems;
using ProjectTracker.Application.Tests.TestSupport;
using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Application.Tests
{
    public class UpdateTaskItemStatusCommandHandlerTests
    {
        [Theory, AutoMoqData]
        public async Task Handle_InvalidTransition_ReturnsFailureAndNeverSaves(
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            UpdateTaskItemStatusCommandHandler handler,
            TaskItem task)
        {
            // Arrange
            task.Status = TaskItemStatus.ToDo;
            taskItemRepoMock
                .Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            var command = new UpdateTaskItemStatusCommand(task.Id, TaskItemStatus.Done);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Cannot change status from ToDo to Done.", result.Error);

            taskItemRepoMock.Verify(r => r.Update(It.IsAny<TaskItem>()), Times.Never);
            taskItemRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory, AutoMoqData]
        public async Task Handle_ValidTransition_SavesAndReturnsSuccess(
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            UpdateTaskItemStatusCommandHandler handler,
            TaskItem task)
        {
            // Arrange
            task.Status = TaskItemStatus.ToDo;
            taskItemRepoMock
                .Setup(r => r.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

            var command = new UpdateTaskItemStatusCommand(task.Id, TaskItemStatus.InProgress);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(TaskItemStatus.InProgress, task.Status);

            taskItemRepoMock.Verify(r => r.Update(task), Times.Once);
            taskItemRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
