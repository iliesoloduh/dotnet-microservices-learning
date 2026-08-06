using AutoFixture;
using AutoFixture.Xunit2;
using ProjectTracker.Domain.Common;
using ProjectTracker.Domain.Entities;
using ProjectTracker.Domain.Enums;

namespace ProjectTracker.Domain.Tests
{
    public class TaskItemTests
    {
        private readonly Fixture _fixture = new();

        #region Plain unit tests, no AutoFixture

        [Fact]
        public void ChangeStatus_FromToDoToInProgress_Succeeds()
        {
            // Arrange
            var task = new TaskItem
            {
                Title = "Test task",
                Priority = 1,
                DueDate = DateTime.UtcNow.AddDays(1),
                ProjectId = 1,
                Status = TaskItemStatus.ToDo
            };

            // Act
            var result = task.ChangeStatus(TaskItemStatus.InProgress);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(TaskItemStatus.InProgress, task.Status);
        }

        [Fact]
        public void ChangeStatus_FromToDoToDone_Fails()
        {
            // Arrange
            var task = new TaskItem
            {
                Title = "Test task",
                Priority = 1,
                DueDate = DateTime.UtcNow.AddDays(1),
                ProjectId = 1,
                Status = TaskItemStatus.ToDo
            };

            // Act
            var result = task.ChangeStatus(TaskItemStatus.Done);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(TaskItemStatus.ToDo, task.Status); // unchanged on failure
        }

        #endregion

        #region Same unit tests using AutoFixture

        [Fact]
        public void ChangeStatus_FromToDoToInProgress_Succeeds_WithAutoFixture()
        {
            // Arrange
            var task = _fixture.Build<TaskItem>()
                .Without(t => t.Project)
                .Without(t => t.Assignee)
                .With(t => t.Status, TaskItemStatus.ToDo)
                .Create();

            // Act
            var result = task.ChangeStatus(TaskItemStatus.InProgress);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(TaskItemStatus.InProgress, task.Status);
        }

        [Fact]
        public void ChangeStatus_FromToDoToDone_Fails_WithAutoFixture()
        {
            // Arrange
            var task = _fixture.Build<TaskItem>()
                .Without(t => t.Project)
                .Without(t => t.Assignee)
                .With(t => t.Status, TaskItemStatus.ToDo)
                .Create();

            // Act
            var result = task.ChangeStatus(TaskItemStatus.Done);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal(TaskItemStatus.ToDo, task.Status); // unchanged on failure
        }

        #endregion

        #region Using AutoFixture [Theory] + [InlineData]

        [Theory]
        [InlineData(TaskItemStatus.ToDo, TaskItemStatus.ToDo, false)]
        [InlineData(TaskItemStatus.ToDo, TaskItemStatus.InProgress, true)]
        [InlineData(TaskItemStatus.ToDo, TaskItemStatus.Done, false)]
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.ToDo, true)]
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.InProgress, false)]
        [InlineData(TaskItemStatus.InProgress, TaskItemStatus.Done, true)]
        [InlineData(TaskItemStatus.Done, TaskItemStatus.ToDo, false)]
        [InlineData(TaskItemStatus.Done, TaskItemStatus.InProgress, false)]
        [InlineData(TaskItemStatus.Done, TaskItemStatus.Done, false)]
        public void ChangeStatus_Transitions(TaskItemStatus from, TaskItemStatus to, bool expectedSuccess)
        {
            // Arrange
            var task = _fixture.Build<TaskItem>()
                .Without(t => t.Project)
                .Without(t => t.Assignee)
                .With(t => t.Status, from)
                .Create();

            // Act
            var result = task.ChangeStatus(to);

            // Assert
            Assert.Equal(expectedSuccess, result.IsSuccess);
            Assert.Equal(expectedSuccess ? to : from, task.Status);
        }

        #endregion

        #region Using AutoFixture.Xunit2 AutoData

        [Theory, AutoData]
        public void Success_SetsIsSuccessTrueAndStoresValue(string value)
        {
            // Act
            var result = Result<string>.Success(value);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.False(result.IsFailure);
            Assert.Equal(value, result.Value);
            Assert.Null(result.Error);
        }

        [Theory, AutoData]
        public void Failure_SetsIsSuccessFalseAndStoresError(string errorMessage)
        {
            // Act
            var result = Result<string>.Failure(errorMessage);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.True(result.IsFailure);
            Assert.Equal(errorMessage, result.Error);
            Assert.Null(result.Value);
        }

        #endregion
    }
}
