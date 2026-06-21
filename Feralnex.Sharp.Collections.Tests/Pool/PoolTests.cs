using System;
using Xunit;

namespace Feralnex.Sharp.Collections.Tests
{
    public class PoolTests
    {
        [Fact]
        public void NewPool_WhenDefaultConstructorUsed_ShouldReturnEmptyInstance()
        {
            // Arrange
            int expectedCount = 0;

            // Act
            Pool<Derived> pool = new Pool<Derived>();

            // Assert
            Assert.Equal(expectedCount, pool.Count);
        }

        [Fact]
        public void Release_WhenInstanceIsNotNull_ShouldIncreaseCount()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            Derived instance = new Derived(5);
            int expectedCount = 1;

            // Act
            pool.Release(instance);

            // Assert
            Assert.Equal(expectedCount, pool.Count);
        }

        [Fact]
        public void Acquire_WhenPoolIsNotEmpty_ShouldReturnInstance()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            Derived expected = new Derived(5);
            int expectedCount = 0;

            // Act
            pool.Release(expected);
            Derived instance = pool.Acquire();

            // Assert
            Assert.Equal(expected, instance);
            Assert.Equal(expectedCount, pool.Count);
        }

        [Fact]
        public void Acquire_WhenPoolIsEmpty_ShouldThrowInvalidOperationException()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();

            // Act
            Assert.Throws<InvalidOperationException>(pool.Acquire);
        }

        [Fact]
        public void Release_WhenInstanceIsNull_ShouldThrowInvalidOperationException()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            Derived? instance = null;

            // Act
            Assert.Throws<ArgumentNullException>(() => pool.Release(instance!));
        }

        [Fact]
        public void AcquireAcceptingCallback_WhenPoolIsEmpty_ShouldUseCallbackAndReturnNewInstance()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            int expectedInstanceValue = 5;

            // Act
            Derived instance = pool.Acquire(() => new Derived(expectedInstanceValue));

            // Assert
            Assert.Equal(expectedInstanceValue, instance.Value);
        }

        [Fact]
        public void TryAcquire_WhenPoolIsNotEmpty_ShouldReturnTrueAndAssignInstance()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            Derived expected = new Derived(5);

            // Act
            pool.Release(expected);
            bool assigned = pool.TryAcquire(out Derived? instance);

            // Assert
            Assert.True(assigned);
            Assert.Equal(expected, instance);
        }

        [Fact]
        public void TryAcquire_WhenPoolIsEmpty_ShouldReturnFalseAndAssignDefaultValue()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();

            // Act
            bool assigned = pool.TryAcquire(out Derived? instance);

            // Assert
            Assert.False(assigned);
            Assert.Equal(default, instance);
        }

        [Fact]
        public void TryRelease_WhenReleasedInstance_ShouldReturnTrue()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            Derived instance = new Derived(5);

            // Act
            bool released = pool.TryRelease(instance);

            // Assert
            Assert.True(released);
        }

        [Fact]
        public void Acquire_WhenTypeHasDefaultConstructor_ShouldUseDefaultConstructorAndReturnNewInstance()
        {
            // Arrange
            Pool<Base> pool = new Pool<Base>();
            int expectedInstanceValue = default;

            // Act
            Base instance = pool.Acquire();

            // Assert
            Assert.Equal(expectedInstanceValue, instance.Value);
        }

        [Fact]
        public void Acquire_WhenProvidedCallbackToCreateNewInstance_ShouldUseOnCreateNewCallbackAndReturnNewInstance()
        {
            // Arrange
            int expectedInstanceValue = 42;
            Pool<Derived> pool = new Pool<Derived>(() => new Derived(expectedInstanceValue));

            // Act
            Derived instance = pool.Acquire();

            // Assert
            Assert.Equal(expectedInstanceValue, instance.Value);
        }

        [Fact]
        public void IsThreadSafe_WhenDefault_ShouldReturnFalse()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();

            // Act & Assert
            Assert.False(pool.IsThreadSafe);
        }

        [Fact]
        public void TryAcquire_WhenHasCreateNewCallback_ShouldReturnInstance()
        {
            // Arrange
            int expectedValue = 99;
            Pool<Derived> pool = new Pool<Derived>(() => new Derived(expectedValue));

            // Act
            bool assigned = pool.TryAcquire(out Derived? instance);

            // Assert
            Assert.True(assigned);
            Assert.NotNull(instance);
            Assert.Equal(expectedValue, instance!.Value);
        }

        [Fact]
        public void TryAcquire_WhenTypeHasDefaultConstructor_ShouldReturnInstance()
        {
            // Arrange
            Pool<Base> pool = new Pool<Base>();

            // Act
            bool assigned = pool.TryAcquire(out Base? instance);

            // Assert
            Assert.True(assigned);
            Assert.NotNull(instance);
            Assert.Equal(0, instance!.Value);
        }

        [Fact]
        public void TryAcquire_WithCallback_WhenPoolIsEmpty_ShouldReturnInstanceFromCallback()
        {
            // Arrange
            int expectedValue = 77;
            Pool<Derived> pool = new Pool<Derived>();

            // Act
            bool assigned = pool.TryAcquire(out Derived? instance, () => new Derived(expectedValue));

            // Assert
            Assert.True(assigned);
            Assert.NotNull(instance);
            Assert.Equal(expectedValue, instance!.Value);
        }

        [Fact]
        public void TryAcquire_WithCallback_WhenPoolHasItems_ShouldReturnExistingInstance()
        {
            // Arrange
            Pool<Derived> pool = new Pool<Derived>();
            Derived expected = new Derived(42);
            pool.Release(expected);

            // Act
            bool assigned = pool.TryAcquire(out Derived? instance, () => new Derived(99));

            // Assert
            Assert.True(assigned);
            Assert.Same(expected, instance);
        }

        [Fact]
        public void IPoolAcquire_WhenPoolIsEmpty_ShouldReturnInstanceFromDefaultConstructor()
        {
            // Arrange
            IPool pool = new Pool<Base>();

            // Act
            object? instance = pool.Acquire();

            // Assert
            Assert.NotNull(instance);
            Assert.IsType<Base>(instance);
        }

        [Fact]
        public void IPoolAcquire_WithCallback_WhenPoolIsEmpty_ShouldReturnInstanceFromCallback()
        {
            // Arrange
            IPool pool = new Pool<Derived>();
            Func<Derived> typedFactory = () => new Derived(55);
            Func<object> callback = typedFactory;

            // Act
            object instance = pool.Acquire(callback);

            // Assert
            Assert.NotNull(instance);
            Assert.IsType<Derived>(instance);
            Assert.Equal(55, ((Derived)instance).Value);
        }

        [Fact]
        public void IPoolTryAcquire_WhenPoolHasNoCreator_ShouldReturnFalse()
        {
            // Arrange — Derived has no default constructor, so _creator is null
            IPool pool = new Pool<Derived>();

            // Act
            bool assigned = pool.TryAcquire(out object? instance);

            // Assert
            Assert.False(assigned);
            Assert.Null(instance);
        }

        [Fact]
        public void IPoolTryAcquire_WithCallback_WhenPoolIsEmpty_ShouldReturnInstanceFromCallback()
        {
            // Arrange
            IPool pool = new Pool<Derived>();
            Func<Derived> typedFactory = () => new Derived(33);
            Func<object> callback = typedFactory;

            // Act
            bool assigned = pool.TryAcquire(out object? instance, callback);

            // Assert
            Assert.True(assigned);
            Assert.NotNull(instance);
            Assert.IsType<Derived>(instance);
            Assert.Equal(33, ((Derived)instance).Value);
        }

        [Fact]
        public void IPoolRelease_WhenValidType_ShouldAddToPool()
        {
            // Arrange
            IPool pool = new Pool<Derived>();
            int initialCount = pool.Count;

            // Act
            pool.Release(new Derived(11));

            // Assert
            Assert.Equal(initialCount + 1, pool.Count);
        }

        [Fact]
        public void IPoolTryRelease_WhenValidType_ShouldReturnTrue()
        {
            // Arrange
            IPool pool = new Pool<Derived>();

            // Act
            bool released = pool.TryRelease(new Derived(22));

            // Assert
            Assert.True(released);
        }
    }
}
