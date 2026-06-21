using Microsoft.Extensions.Hosting;
using System;
using System.Threading.Tasks;
using Xunit;

namespace Feralnex.Sharp.Collections.Tests
{
    [CollectionDefinition("Sequential Tests", DisableParallelization = true)]
    [Collection("Sequential Tests")]
    public class SingletonsTests : IDisposable
    {
        public void Dispose()
        {
            Singletons.Clear();
        }

        [Fact]
        public void Add_WhenSingletonDoesNotExist_ShouldAddSingleton()
        {
            // Arrange
            Base instance = new Base();

            // Act
            bool containsBeforeAdd = Singletons.Contains<Base>();
            Singletons.Add(instance);
            bool containsAfterAdd = Singletons.Contains<Base>();

            // Assert
            Assert.False(containsBeforeAdd);
            Assert.True(containsAfterAdd);
        }

        [Fact]
        public void Add_WhenSingletonAlreadyExists_ShouldThrowInvalidOperationException()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act & Assert
            Assert.Throws<InvalidOperationException>(() => Singletons.Add(instance));
        }

        [Fact]
        public void TryAdd_WhenSingletonDoesNotExist_ShouldAddSingleton()
        {
            // Arrange
            Base instance = new Base();

            // Act
            bool added = Singletons.TryAdd(instance);
            bool contains = Singletons.Contains<Base>();

            // Assert
            Assert.True(added);
            Assert.True(contains);
        }

        [Fact]
        public void TryAdd_WhenSingletonAlreadyExists_ShouldReturnFalse()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            bool added = Singletons.TryAdd(instance);

            // Assert
            Assert.False(added);
        }

        [Fact]
        public void Remove_WhenSingletonExists_ShouldRemoveSingleton()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            bool removed = Singletons.Remove<Base>();
            bool contains = Singletons.Contains<Base>();

            // Assert
            Assert.True(removed);
            Assert.False(contains);
        }

        [Fact]
        public void Remove_WhenSingletonDoesNotExist_ShouldReturnFalse()
        {
            // Act
            bool removed = Singletons.Remove<Base>();

            // Assert
            Assert.False(removed);
        }

        [Fact]
        public void RemoveAll_WhenMatchingSingletonExists_ShouldRemoveMatchingSingleton()
        {
            // Arrange
            Base first = new Base();
            Derived second = new Derived(10);
            Singletons.TryAdd(first);
            Singletons.TryAdd(second);

            // Act
            int removedCount = Singletons.RemoveAll(type => type == typeof(Base));

            // Assert
            Assert.Equal(1, removedCount);
            Assert.False(Singletons.Contains<Base>());
            Assert.True(Singletons.Contains<Derived>());
        }

        [Fact]
        public void RemoveAll_WhenNoMatchingSingletonExists_ShouldNotRemoveAnything()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            int removedCount = Singletons.RemoveAll(type => type == typeof(Derived));

            // Assert
            Assert.Equal(0, removedCount);
            Assert.True(Singletons.Contains<Base>());
        }

        [Fact]
        public void Contains_WhenSingletonDoesNotExist_ShouldReturnFalse()
        {
            // Act
            bool contains = Singletons.Contains<Base>();

            // Assert
            Assert.False(contains);
        }

        [Fact]
        public void Contains_WhenSingletonExists_ShouldReturnTrue()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            bool contains = Singletons.Contains<Base>();

            // Assert
            Assert.True(contains);
        }

        [Fact]
        public void Any_WhenMatchingTypeExists_ShouldReturnTrue()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            bool any = Singletons.Any(type => type == typeof(Base));

            // Assert
            Assert.True(any);
        }

        [Fact]
        public void Any_WhenNoMatchingTypeExists_ShouldReturnFalse()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            bool any = Singletons.Any(type => type == typeof(Derived));

            // Assert
            Assert.False(any);
        }

        [Fact]
        public void TryGet_WhenSingletonDoesNotExist_ShouldReturnFalseAndAssignNull()
        {
            // Act
            Base? retrieved;
            bool result = Singletons.TryGet(out retrieved);

            // Assert
            Assert.False(result);
            Assert.Null(retrieved);
        }

        [Fact]
        public void TryGet_WhenSingletonExists_ShouldReturnTrueAndAssignInstance()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            Base? retrieved;
            bool result = Singletons.TryGet(out retrieved);

            // Assert
            Assert.True(result);
            Assert.Equal(instance, retrieved);
        }

        [Fact]
        public void GetOrAdd_WhenSingletonExists_ShouldReturnExistingInstance()
        {
            // Arrange
            Base instance = new Base();
            Singletons.Add(instance);

            // Act
            Base result = Singletons.GetOrAdd(() => new Base());

            // Assert
            Assert.Same(instance, result);
        }

        [Fact]
        public void GetOrAdd_WhenSingletonDoesNotExist_ShouldCreateAndReturnNewInstance()
        {
            // Arrange
            Base created = new Base();

            // Act
            Base result = Singletons.GetOrAdd(() => created);

            // Assert
            Assert.Same(created, result);
            Assert.True(Singletons.Contains<Base>());
        }

        [Fact]
        public void GetOrAdd_WhenInvokedMoreThanOnce_ShouldReturnSameInstance()
        {
            // Arrange
            Base created = new Base();
            Base alternative = new Base();

            // Act
            Base first = Singletons.GetOrAdd(() => created);
            Base second = Singletons.GetOrAdd(() => alternative);

            // Assert
            Assert.Same(created, first);
            Assert.Same(created, second);
        }

        [Fact]
        public async Task Contains_WhenConfiguredSingleton_ShouldInjectSingletonProviders()
        {
            // Arrange
            using IHost host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.ConfigureSingleton<TestSettings>();
                })
                .Build();

            // Act
            await host.StartAsync();

            bool result = Singletons.Contains<TestSettings>();

            await host.StopAsync();

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task TryGet_WhenTypeMatches_ShouldReturnTrueAndAssignSingleton()
        {
            // Arrange
            using IHost host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.ConfigureSingleton<TestSettings>();
                })
                .Build();

            // Act
            await host.StartAsync();

            bool result = Singletons.TryGet(out TestSettings? retrievedSettings);

            await host.StopAsync();

            // Assert
            Assert.True(result);
            Assert.NotNull(retrievedSettings);
        }

        [Fact]
        public async Task TryGet_WhenTypeMismatches_ShouldReturnFalseAndAssignDefaultSingleton()
        {
            // Arrange
            using IHost host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    services.ConfigureSingleton<TestSettings>();
                })
                .Build();

            // Act
            await host.StartAsync();

            bool result = Singletons.TryGet(out object? retrievedSettings);

            await host.StopAsync();

            // Assert
            Assert.False(result);
            Assert.Null(retrievedSettings);
        }

        [Fact]
        public void Clear_WhenThereAreSomeSingletons_ShouldRemoveAllSingletons()
        {
            // Arrange
            long expectedTimeout = 10000;
            TestSettings settings = new TestSettings()
            {
                IsEnabled = true,
                Timeout = expectedTimeout
            };

            // Act
            bool wasAdded = Singletons.TryAdd(settings);

            Singletons.Clear();

            bool result = Singletons.Contains<TestSettings>();

            // Assert
            Assert.True(wasAdded);
            Assert.False(result);
        }
    }
}
