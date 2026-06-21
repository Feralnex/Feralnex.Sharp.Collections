using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Feralnex.Sharp.Collections.Tests
{
    public class ConcurrentIdPoolTests
    {
        [Fact]
        public void DefaultConstructor_WhenCalled_ShouldRentFirstId()
        {
            // Arrange & Act
            ConcurrentIdPool pool = new ConcurrentIdPool();

            // Assert
            Assert.True(pool.TryRent(out int id));
            Assert.Equal(1, id);
        }

        [Fact]
        public void Constructor_WhenMaxIdIsZero_ShouldExhaustImmediately()
        {
            // Arrange & Act
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 0);

            // Assert
            Assert.False(pool.TryRent(out int id));
            Assert.Equal(0, id);
        }

        [Fact]
        public void Constructor_WhenMaxIdIsNegative_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => new ConcurrentIdPool(maxId: -1));
        }

        [Fact]
        public void TryRent_WhenPoolIsEmpty_ShouldReturnFirstId()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 10);

            // Act
            bool succeeded = pool.TryRent(out int id);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(1, id);
        }

        [Fact]
        public void TryRent_WhenCalledMultipleTimes_ShouldReturnSequentialIds()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 10);

            // Act
            pool.TryRent(out int first);
            pool.TryRent(out int second);
            pool.TryRent(out int third);

            // Assert
            Assert.Equal(1, first);
            Assert.Equal(2, second);
            Assert.Equal(3, third);
        }

        [Fact]
        public void TryRent_WhenPoolIsExhausted_ShouldReturnFalse()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 2);

            // Act
            pool.TryRent(out _);
            pool.TryRent(out _);
            bool succeeded = pool.TryRent(out int id);

            // Assert
            Assert.False(succeeded);
            Assert.Equal(0, id);
        }

        [Fact]
        public void ReturnAndRent_WhenIdIsReturned_ShouldReuseIt()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 10);
            pool.TryRent(out int first);

            // Act
            pool.Return(first);
            bool succeeded = pool.TryRent(out int reused);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(first, reused);
        }

        [Fact]
        public void ReturnAndRent_WhenMultipleIdsAreReturned_ShouldReuseInOrder()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 10);
            pool.TryRent(out int first);
            pool.TryRent(out int second);

            // Act
            pool.Return(first);
            pool.Return(second);
            pool.TryRent(out int reused1);
            pool.TryRent(out int reused2);

            // Assert
            Assert.Equal(first, reused1);
            Assert.Equal(second, reused2);
        }

        [Fact]
        public void Return_WhenIdIsNegative_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool();

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => pool.Return(-1));
        }

        [Fact]
        public void Return_WhenIdExceedsMaxId_ShouldThrowArgumentOutOfRangeException()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 5);

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => pool.Return(6));
        }

        [Fact]
        public void ReturnAndRent_WhenPoolExhausted_ShouldResumeFromReturnedId()
        {
            // Arrange
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: 2);
            pool.TryRent(out int first);
            pool.TryRent(out _);

            // Act — pool is exhausted, then return and rent again
            pool.Return(first);
            bool succeeded = pool.TryRent(out int id);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(first, id);
        }

        [Fact]
        public void ConcurrentRents_WhenMultipleThreadsRent_ShouldReturnUniqueIds()
        {
            // Arrange
            int numberOfThreads = 5;
            int idsPerThread = 1000;
            int totalIds = numberOfThreads * idsPerThread;
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: totalIds);
            int[] rentedIds = new int[totalIds];
            int rentedCount = 0;

            // Act
            Parallel.For(0, numberOfThreads, _ =>
            {
                for (int index = 0; index < idsPerThread; index++)
                {
                    if (pool.TryRent(out int id))
                    {
                        int slot = Interlocked.Increment(ref rentedCount);
                        rentedIds[slot - 1] = id;
                    }
                }
            });

            // Assert — all IDs are unique (no duplicates)
            Array.Sort(rentedIds);
            for (int index = 1; index < totalIds; index++)
                Assert.NotEqual(rentedIds[index - 1], rentedIds[index]);
        }

        [Fact]
        public void ConcurrentRentAndReturn_WhenMultipleThreadsRentAndReturn_ShouldMaintainCorrectCount()
        {
            // Arrange
            int numberOfThreads = 4;
            int iterations = 500;
            ConcurrentIdPool pool = new ConcurrentIdPool(maxId: numberOfThreads * iterations);
            int rentedCount = 0;

            // Act — each thread rents an ID, returns it, and repeats
            Parallel.For(0, numberOfThreads, _ =>
            {
                for (int index = 0; index < iterations; index++)
                {
                    if (pool.TryRent(out int id))
                    {
                        Interlocked.Increment(ref rentedCount);
                        pool.Return(id);
                    }
                }
            });

            // Assert — all rent attempts succeeded because IDs were returned
            Assert.Equal(numberOfThreads * iterations, rentedCount);
        }
    }
}
