using AutoFixture.Xunit2;
using Moq;
using ProjectTracker.Application.Abstractions;
using ProjectTracker.Application.Commands.TaskItems;
using ProjectTracker.Application.Tests.TestSupport;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Tests
{
    public class AssignTaskItemCommandHandlerTests
    {
        [Theory, AutoMoqData]
        public async Task Handle_TaskDoesNotExist_ReturnsFailure(
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            AssignTaskItemCommandHandler handler,
            AssignTaskItemCommand command)
        {
            // Arrange
            taskItemRepoMock
                .Setup(r => r.GetByIdAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((TaskItem)null!);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("Task not found.", result.Error);
        }

        [Theory, AutoMoqData]
        public async Task Handle_UserDoesNotExist_ReturnsFailure(
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            [Frozen] Mock<IUserRepository> userRepoMock,
            AssignTaskItemCommandHandler handler,
            TaskItem taskItem,
            int userId)
        {
            // Arrange
            var command = new AssignTaskItemCommand(taskItem.Id, userId);

            taskItemRepoMock
                .Setup(r => r.GetByIdAsync(taskItem.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(taskItem);

            userRepoMock
                .Setup(r => r.ExistsAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("User not found.", result.Error);

            taskItemRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Theory, AutoMoqData]
        public async Task Handle_ValidUserId_AssignsTaskAndSaves(
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            [Frozen] Mock<IUserRepository> userRepoMock,
            AssignTaskItemCommandHandler handler,
            TaskItem taskItem,
            int userId)
        {
            // Arrange
            var command = new AssignTaskItemCommand(taskItem.Id, userId);

            taskItemRepoMock
                .Setup(r => r.GetByIdAsync(taskItem.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(taskItem);

            userRepoMock
                .Setup(r => r.ExistsAsync(userId, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            // Act
            var result = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Null(result.Error);
            Assert.Equal(userId, taskItem.AssigneeId);

            taskItemRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Theory, AutoMoqData]
        public async Task Handle_NullUserId_UnassignsTaskWithoutCheckingUser(
            [Frozen] Mock<ITaskItemRepository> taskItemRepoMock,
            [Frozen] Mock<IUserRepository> userRepoMock,
            AssignTaskItemCommandHandler handler,
            TaskItem taskItem)
        {
            var command = new AssignTaskItemCommand(taskItem.Id, null);

            taskItemRepoMock
                .Setup(r => r.GetByIdAsync(taskItem.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(taskItem);

            var result = await handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Null(taskItem.AssigneeId);

            userRepoMock.Verify(r => r.ExistsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
            taskItemRepoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
