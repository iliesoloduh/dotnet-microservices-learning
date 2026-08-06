using AutoFixture;
using ProjectTracker.Domain.Entities;

namespace ProjectTracker.Application.Tests
{
    public class FixtureRecursionTests
    {
        [Fact]
        public void PlainFixture_ThrowsOnCircularEntity()
        {
            var plainFixture = new Fixture();
            Assert.ThrowsAny<ObjectCreationException>(() => plainFixture.Create<Project>());
        }

        [Fact]
        public void FixtureWithOmitOnRecursion_CreatesCircularEntitySafely()
        {
            var fixture = new Fixture();
            fixture.Behaviors.OfType<ThrowingRecursionBehavior>().ToList()
                .ForEach(b => fixture.Behaviors.Remove(b));
            fixture.Behaviors.Add(new OmitOnRecursionBehavior());

            var project = fixture.Create<Project>();

            Assert.NotNull(project);
        }
    }
}
