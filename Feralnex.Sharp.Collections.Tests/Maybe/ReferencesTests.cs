using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Feralnex.Sharp.Collections.Tests
{
    public class ReferencesTests
    {
        private Random _random;

        public ReferencesTests()
            => _random = new Random();

        [Fact]
        public void Initialization_WhenUsedDefaultConstructor_ShouldSetHasSomeToFalse()
        {
            // Arrange and Act
            References<string> references = new References<string>();

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void Initialization_WhenProvidedObjectReference_ShouldSetHasSomeToTrue()
        {
            // Arrange
            string target = nameof(target);

            // Act
            References<string> references = new References<string>(target);

            // Assert
            Assert.True(references.HasSome);
        }

        [Fact]
        public void Initialization_WhenProvidedObjectReferences_ShouldSetHasSomeToTrue()
        {
            // Arrange
            string[] targets = [nameof(Reference<string>), nameof(targets)];

            // Act
            References<string> references = new References<string>(targets);

            // Assert
            Assert.True(references.HasSome);
        }

        [Fact]
        public void Initialization_WhenProvidedNullReference_ShouldSetHasSomeToFalse()
        {
            // Arrange
            string target = null!;

            // Act
            References<string> references = new References<string>(target);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void TryGetAtInvokedWithAnyIndex_WhenReferencesDoesNotHaveSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            References<string> references = new References<string>();
            int index = _random.Next(0, int.MaxValue);

            // Act
            bool success = references.TryGetAt(index, out string? output);

            // Assert
            Assert.False(success);
            Assert.Equal(default, output);
        }

        [Fact]
        public void TryGetAtInvokedWithIndexInRangeOfReferences_WhenReferencesHasSome_ShouldReturnTrueAndAssignOutput()
        {
            // Arrange
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>(targets);
            int index = _random.Next(0, targets.Length);

            // Act
            bool success = references.TryGetAt(index, out string? output);

            // Assert
            Assert.True(success);
            Assert.Equal(targets[index], output);
        }

        [Fact]
        public void TryGetAtInvokedWithIndexExceedingRangeOfReferences_WhenReferenceHasSome_ShouldReturnFalseAndAssignDefaultOutput()
        {
            // Arrange
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>(targets);
            int index = _random.Next(targets.Length, int.MaxValue);

            // Act
            bool success = references.TryGetAt(index, out string? output);

            // Assert
            Assert.False(success);
            Assert.Equal(default, output);
        }

        [Fact]
        public void AddingNonNullObjectReference_WhenReferencesDoesNotHaveSome_ShouldAddObjectReferenceAndSetHasSomeFlagToTrue()
        {
            // Arrange
            string target = nameof(target);
            References<string> references = new References<string>();

            // Act
            references.Add(target);
            bool success = references.TryGetAt(0, out string? output);

            // Assert
            Assert.True(success);
            Assert.True(references.HasSome);
            Assert.Equal(target, output);
        }

        [Fact]
        public void AddingNullObjectReference_WhenReferencesDoesNotHaveSome_ShouldSetHasSomeToFalse()
        {
            // Arrange
            string target = null!;
            References<string> references = new References<string>();

            // Act
            references.Add(target);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void AddingNullObjectReferences_WhenReferencesDoesNotHaveSome_ShouldSetHasSomeFlagToFalse()
        {
            // Arrange
            string[] targets = [null!, null!];
            References<string> references = new References<string>();

            // Act
            references.Add(targets);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void RemovingNonNullObjectReference_WhenReferencesDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            string target = nameof(target);
            References<string> references = new References<string>();

            // Act
            references.Remove(target);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void RemovingNullObjectReference_WhenReferencesDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            string target = null!;
            References<string> references = new References<string>();

            // Act
            references.Remove(target);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void RemovingNonNullObjectReference_WhenReferencesHasSome_ShouldRemoveMatchingObjectReference()
        {
            // Arrange
            string target = nameof(target);
            References<string> references = new References<string>(target);

            // Act
            references.Remove(target);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void RemovingNullObjectReference_WhenReferencesHasSome_ShouldDoNothing()
        {
            // Arrange
            string nullTarget = null!;
            string target = nameof(target);
            References<string> references = new References<string>(target);

            // Act
            references.Remove(nullTarget);

            // Assert
            Assert.True(references.HasSome);
        }

        [Fact]
        public void RemovingNonNullObjectReferences_WhenReferencesDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>();

            // Act
            references.Remove(targets);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void RemovingNullObjectReferences_WhenReferencesDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            string[] targets = [null!, null!];
            References<string> references = new References<string>();

            // Act
            references.Remove(targets);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void RemovingObjectReferences_WhenReferencesHaveSome_ShouldRemoveMatchingObjectReferences()
        {
            // Arrange
            string[] targets = [nameof(Reference<string>), null!, nameof(targets),
                                nameof(Reference<string>), nameof(targets), null!,
                                null!, nameof(Reference<string>), nameof(targets)];
            string[] nonNullTargets = targets.Where(target => target is not null).ToArray();
            References<string> references = new References<string>(targets);

            // Act
            references.Remove(nonNullTargets);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void Clear_WhenReferencesDoesNotHaveSome_ShouldDoNothing()
        {
            // Arrange
            References<string> references = new References<string>();
            bool hasSomeBeforeClear = references.HasSome;
            int countBeforeClear = references.Count;

            // Act
            references.Clear();

            // Assert
            Assert.Equal(hasSomeBeforeClear, references.HasSome);
            Assert.Equal(countBeforeClear, references.Count);
        }

        [Fact]
        public void Clear_WhenReferenceHasSome_ShouldResetReference()
        {
            // Arrange
            string[] targets = [nameof(Reference<string>), null!, nameof(targets),
                                nameof(Reference<string>), nameof(targets), null!,
                                null!, nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>(targets);
            bool hasSomeBeforeClear = references.HasSome;
            int countBeforeClear = references.Count;

            // Act
            references.Clear();

            // Assert
            Assert.NotEqual(hasSomeBeforeClear, references.HasSome);
            Assert.NotEqual(countBeforeClear, references.Count);
        }

        [Fact]
        public void IfNoneInvokedWithAction_WhenReferencesDoesNotHaveSome_ShouldInvokeProvidedActionAndReturnTrue()
        {
            // Arrange
            bool onNoneInvoked = default;
            References<string> references = new References<string>();
            void onNone() => onNoneInvoked = true;

            // Act
            bool matched = references.IfNone(onNone);

            // Assert
            Assert.True(matched);
            Assert.True(onNoneInvoked);
        }

        [Fact]
        public void IfNoneInvokedWithAction_WhenReferencesHasSome_ShouldReturnFalse()
        {
            // Arrange
            bool onNoneInvoked = default;
            string target = nameof(target);
            References<string> references = new References<string>(target);
            void onNone() => onNoneInvoked = true;

            // Act
            bool matched = references.IfNone(onNone);

            // Assert
            Assert.False(matched);
            Assert.False(onNoneInvoked);
        }

        [Fact]
        public void IfNoneInvokedWithInputAndActionAcceptingInput_WhenReferencesDoesNotHaveSome_ShouldInvokeProvidedActionPassingInputAndReturnTrue()
        {
            // Arrange
            bool onNoneInvoked = default;
            string input = nameof(input);
            References<string> references = new References<string>();
            void onNone(string noneInput)
            {
                // Assert
                Assert.Equal(input, noneInput);

                onNoneInvoked = true;
            };

            // Act
            bool matched = references.IfNone(onNone, input);

            // Assert
            Assert.True(matched);
            Assert.True(onNoneInvoked);
        }

        [Fact]
        public void IfNoneInvokedWithInputAndActionAcceptingInput_WhenReferencesHasSome_ShouldReturnFalse()
        {
            // Arrange
            bool onNoneInvoked = default;
            string target = nameof(target);
            string input = nameof(input);
            References<string> references = new References<string>(target);
            void onNone(string noneInput)
            {
                // Assert
                Assert.Equal(input, noneInput);

                onNoneInvoked = true;
            };

            // Act
            bool matched = references.IfNone(onNone, input);

            // Assert
            Assert.False(matched);
            Assert.False(onNoneInvoked);
        }

        [Fact]
        public void IfSomeInvokedWithAction_WhenReferencesHasSome_ShouldInvokeProvidedActionAndReturnTrue()
        {
            // Arrange
            int onSomeInvokedCount = default;
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>(targets);
            void onSome() => onSomeInvokedCount++;

            // Act
            bool matched = references.IfSome(onSome);

            // Assert
            Assert.True(matched);
            Assert.Equal(1, onSomeInvokedCount);
        }

        [Fact]
        public void IfSomeInvokedWithAction_WhenReferencesDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            int onSomeInvokedCount = default;
            References<string> references = new References<string>();
            void onSome() => onSomeInvokedCount++;

            // Act
            bool matched = references.IfSome(onSome);

            // Assert
            Assert.False(matched);
            Assert.Equal(default, onSomeInvokedCount);
        }

        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingInput_WhenReferencesHasSome_ShouldInvokeProvidedActionPassingInputAndReturnTrue()
        {
            // Arrange
            int onSomeInvokedCount = default;
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            string input = nameof(input);
            References<string> references = new References<string>(targets);
            void onSome(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvokedCount++;
            };

            // Act
            bool matched = references.IfSome(onSome, input);

            // Assert
            Assert.True(matched);
            Assert.Equal(1, onSomeInvokedCount);
        }

        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingInput_WhenReferencesDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            int onSomeInvokedCount = default;
            string input = nameof(input);
            References<string> references = new References<string>();
            void onSome(string someInput) => onSomeInvokedCount++;

            // Act
            bool matched = references.IfSome(onSome, input);

            // Assert
            Assert.False(matched);
            Assert.Equal(default, onSomeInvokedCount); ;
        }

        [Fact]
        public void IfSomeInvokedWithActionAcceptingTarget_WhenReferencesHasSome_ShouldInvokeProvidedActionForEachTargetPassingTargetAndReturnTrue()
        {
            // Arrange
            int onSomeInvokedCount = default;
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>(targets);
            void onSome(string someTarget)
            {
                // Assert
                Assert.Contains(someTarget, targets);

                onSomeInvokedCount++;
            };

            // Act
            bool matched = references.IfSome(onSome);

            // Assert
            Assert.True(matched);
            Assert.Equal(targets.Length, onSomeInvokedCount);
        }

        [Fact]
        public void IfSomeInvokedWithActionAcceptingTarget_WhenReferencesDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            int onSomeInvokedCount = default;
            References<string> references = new References<string>();
            void onSome(string someTarget) => onSomeInvokedCount++;

            // Act
            bool matched = references.IfSome(onSome);

            // Assert
            Assert.False(matched);
            Assert.Equal(default, onSomeInvokedCount);
        }

        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingTargetAndInput_WhenReferencesHasSome_ShouldInvokeProvidedActionForEachTargetPassingTargetAndInputAndReturnTrue()
        {
            // Arrange
            int onSomeInvokedCount = default;
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            string input = nameof(input);
            References<string> references = new References<string>(targets);
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Contains(someTarget, targets);
                Assert.Equal(input, someInput);

                onSomeInvokedCount++;
            };

            // Act
            bool matched = references.IfSome(onSome, input);

            // Assert
            Assert.True(matched);
            Assert.Equal(targets.Length, onSomeInvokedCount);
        }

        [Fact]
        public void IfSomeInvokedWithInputAndActionAcceptingTargetAndInput_WhenReferencesDoesNotHaveSome_ShouldReturnFalse()
        {
            // Arrange
            int onSomeInvokedCount = default;
            string input = nameof(input);
            References<string> references = new References<string>();
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvokedCount++;
            };

            // Act
            bool matched = references.IfSome(onSome, input);

            // Assert
            Assert.False(matched);
            Assert.Equal(default, onSomeInvokedCount); ;
        }

        [Fact]
        public void MatchInvokedWithActionAcceptingTargetAndAction_WhenReferencesHasSome_ShouldInvokeProvidedActionForEachTargetPassingTarget()
        {
            // Arrange
            int onSomeInvokedCount = default;
            bool onNoneInvoked = default;
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            References<string> references = new References<string>(targets);
            void onSome(string someTarget)
            {
                // Assert
                Assert.Contains(someTarget, targets);

                onSomeInvokedCount++;
            };
            void onNone() => onNoneInvoked = true;

            // Act
            references.Match(onSome, onNone);

            // Assert
            Assert.Equal(targets.Length, onSomeInvokedCount);
            Assert.False(onNoneInvoked);
        }

        [Fact]
        public void MatchInvokedWithActionAcceptingTargetAndAction_WhenReferencesDoesNotHaveSome_ShouldInvokeProvidedAction()
        {
            // Arrange
            int onSomeInvokedCount = default;
            bool onNoneInvoked = default;
            References<string> references = new References<string>();
            void onSome(string someTarget) => onSomeInvokedCount++;
            void onNone() => onNoneInvoked = true;

            // Act
            references.Match(onSome, onNone);

            // Assert
            Assert.Equal(default, onSomeInvokedCount);
            Assert.True(onNoneInvoked);
        }

        [Fact]
        public void MatchInvokedWithInputAndWithActionAcceptingTargetAndInputAndActionAcceptingInput_WhenReferencesHasSome_ShouldInvokeProvidedActionForEachTargetPassingTargetAndInput()
        {
            // Arrange
            int onSomeInvokedCount = default;
            bool onNoneInvoked = default;
            string[] targets = [nameof(Reference<string>), nameof(targets)];
            string input = nameof(input);
            References<string> references = new References<string>(targets);
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Contains(someTarget, targets);
                Assert.Equal(input, someInput);

                onSomeInvokedCount++;
            };
            void onNone(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onNoneInvoked = true;
            };

            // Act
            references.Match(onSome, onNone, input);

            // Assert
            Assert.Equal(targets.Length, onSomeInvokedCount);
            Assert.False(onNoneInvoked);
        }

        [Fact]
        public void MatchInvokedWithInputAndActionAcceptingTargetAndInputAndActionAcceptingInput_WhenReferencesDoesNotHaveSome_ShouldInvokeProvidedActionPassingInput()
        {
            // Arrange
            int onSomeInvokedCount = default;
            bool onNoneInvoked = default;
            string input = nameof(input);
            References<string> references = new References<string>();
            void onSome(string someTarget, string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onSomeInvokedCount++;
            };
            void onNone(string someInput)
            {
                // Assert
                Assert.Equal(input, someInput);

                onNoneInvoked = true;
            };

            // Act
            references.Match(onSome, onNone, input);

            // Assert
            Assert.Equal(default, onSomeInvokedCount);
            Assert.True(onNoneInvoked);
        }

        [Fact]
        public void ImplicitConversion_WhenTargetProvided_ShouldCreateReferencesWithHasSome()
        {
            // Arrange
            string target = nameof(target);

            // Act
            References<string> references = target;

            // Assert
            Assert.NotNull(references);
            Assert.True(references.HasSome);
        }

        [Fact]
        public void ImplicitConversion_WhenTargetIsNull_ShouldCreateReferencesWithoutHasSome()
        {
            // Arrange
            string? target = null;

            // Act
            References<string> references = target!;

            // Assert
            Assert.NotNull(references);
            Assert.False(references.HasSome);
        }

        [Fact]
        public void ImplicitConversion_WhenTargetArray_ShouldCreateReferencesWithHasSome()
        {
            // Arrange
            string[] targets = ["a", "b"];

            // Act
            References<string> references = targets;

            // Assert
            Assert.NotNull(references);
            Assert.True(references.HasSome);
        }

        [Fact]
        public void ImplicitConversion_WhenArrayIsEmpty_ShouldCreateReferencesWithZeroCount()
        {
            // Arrange
            string[] targets = [];

            // Act
            References<string> references = targets;

            // Assert
            Assert.NotNull(references);
            Assert.True(references.HasSome);
            Assert.Equal(0, references.Count);
        }

        [Fact]
        public void Add_WhenListProvided_ShouldAddItems()
        {
            // Arrange
            References<string> references = new References<string>();
            List<string> targets = ["a", "b"];

            // Act
            references.Add(targets);

            // Assert
            Assert.True(references.HasSome);
            Assert.Equal(2, references.Count);
        }

        [Fact]
        public void Remove_WhenListProvided_ShouldRemoveItems()
        {
            // Arrange
            References<string> references = new References<string>(["a", "b"]);
            List<string> targets = ["a", "b"];

            // Act
            references.Remove(targets);

            // Assert
            Assert.False(references.HasSome);
        }

        [Fact]
        public void Clear_WhenHasSomeIsFalse_ShouldNotChangeState()
        {
            // Arrange
            References<string> references = new References<string>();

            // Act
            references.Clear();

            // Assert
            Assert.False(references.HasSome);
            Assert.Equal(0, references.Count);
        }

        [Fact]
        public void IfNone_WhenHasSomeIsFalse_ShouldReturnNoneOutput()
        {
            // Arrange
            References<string> references = new References<string>();
            string expected = "none";

            // Act
            bool matched = references.IfNone(() => expected, out string? output);

            // Assert
            Assert.True(matched);
            Assert.Equal(expected, output);
        }

        [Fact]
        public void IfNone_WhenHasSomeIsTrue_ShouldReturnFalse()
        {
            // Arrange
            References<string> references = new References<string>("target");
            bool noneCalled = false;

            // Act
            bool matched = references.IfNone(() => { noneCalled = true; return "none"; }, out string? output);

            // Assert
            Assert.False(matched);
            Assert.False(noneCalled);
            Assert.Null(output);
        }

        [Fact]
        public void IfNoneWithInput_WhenHasSomeIsFalse_ShouldReturnNoneOutput()
        {
            // Arrange
            References<string> references = new References<string>();
            string input = "input";

            // Act
            bool matched = references.IfNone((string index) => index + "_result", input, out string? output);

            // Assert
            Assert.True(matched);
            Assert.Equal("input_result", output);
        }

        [Fact]
        public void IfSome_WhenHasSomeIsTrue_ShouldReturnSomeOutput()
        {
            // Arrange
            References<string> references = new References<string>("target");

            // Act
            bool matched = references.IfSome(() => "some_result", out string? output);

            // Assert
            Assert.True(matched);
            Assert.Equal("some_result", output);
        }

        [Fact]
        public void IfSome_WhenHasSomeIsFalse_ShouldReturnFalse()
        {
            // Arrange
            References<string> references = new References<string>();

            // Act
            bool matched = references.IfSome(() => "some_result", out string? output);

            // Assert
            Assert.False(matched);
            Assert.Null(output);
        }

        [Fact]
        public void IfSomeWithInput_WhenHasSomeIsTrue_ShouldReturnSomeOutput()
        {
            // Arrange
            References<string> references = new References<string>("target");

            // Act
            bool matched = references.IfSome((string index) => index + "_result", "input", out string? output);

            // Assert
            Assert.True(matched);
            Assert.Equal("input_result", output);
        }

        [Fact]
        public void Match_WhenHasSomeIsTrue_ShouldReturnSomeOutput()
        {
            // Arrange
            References<string> references = new References<string>("target");

            // Act
            string output = references.Match(() => "some", () => "none");

            // Assert
            Assert.Equal("some", output);
        }

        [Fact]
        public void Match_WhenHasSomeIsFalse_ShouldReturnNoneOutput()
        {
            // Arrange
            References<string> references = new References<string>();

            // Act
            string output = references.Match(() => "some", () => "none");

            // Assert
            Assert.Equal("none", output);
        }

        [Fact]
        public void MatchWithInput_WhenHasSomeIsTrue_ShouldReturnSomeOutput()
        {
            // Arrange
            References<string> references = new References<string>("target");

            // Act
            string output = references.Match((string index) => index + "_some", (string index) => index + "_none", "input");

            // Assert
            Assert.Equal("input_some", output);
        }

        [Fact]
        public void MatchWithInput_WhenHasSomeIsFalse_ShouldReturnNoneOutput()
        {
            // Arrange
            References<string> references = new References<string>();

            // Act
            string output = references.Match((string index) => index + "_some", (string index) => index + "_none", "input");

            // Assert
            Assert.Equal("input_none", output);
        }

        [Fact]
        public void Add_WhenArrayOfValidItems_ShouldAddAllToEmptySelection()
        {
            // Arrange
            References<string> references = new References<string>();

            // Act
            references.Add((string[])["a", "b", "c"]);

            // Assert
            Assert.True(references.HasSome);
            Assert.Equal(3, references.Count);
        }

        [Fact]
        public void Add_WhenArrayAppendedToExisting_ShouldAppendToExisting()
        {
            // Arrange
            References<string> references = new References<string>("a");

            // Act
            references.Add((string[])["b", "c"]);

            // Assert
            Assert.True(references.HasSome);
            Assert.Equal(3, references.Count);
        }

        [Fact]
        public void Constructor_WhenSingleElementArray_ShouldCreateManyWithTarget()
        {
            // Arrange & Act
            References<string> references = new References<string>(["only"]);

            // Assert
            Assert.True(references.HasSome);
            Assert.Equal(1, references.Count);
            Assert.True(references.TryGetAt(0, out string? item));
            Assert.Equal("only", item);
        }

        [Fact]
        public void IfSome_WhenMultipleItems_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>((string[])["a", "b", "c"]);
            int count = 0;

            // Act
            bool matched = references.IfSome(() => count++);

            // Assert
            Assert.True(matched);
            Assert.Equal(1, count);
        }

        [Fact]
        public void IfSomeWithInput_WhenMultipleItems_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>((string[])["a", "b", "c"]);
            int count = 0;

            // Act
            bool matched = references.IfSome((string index) => count++, "input");

            // Assert
            Assert.True(matched);
            Assert.Equal(1, count);
        }

        [Fact]
        public void IfSome_WhenMultipleTargets_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>((string[])["a", "b", "c"]);
            int count = 0;

            // Act
            bool matched = references.IfSome((string t) => count++);

            // Assert
            Assert.True(matched);
            Assert.Equal(3, count);
        }

        [Fact]
        public void IfSomeWithInput_WhenMultipleTargets_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>((string[])["a", "b", "c"]);
            int count = 0;

            // Act
            bool matched = references.IfSome((string t, string index) => count++, "input");

            // Assert
            Assert.True(matched);
            Assert.Equal(3, count);
        }

        [Fact]
        public void IfNoneWithInput_WhenHasSomeIsTrue_ShouldReturnFalse()
        {
            // Arrange
            References<string> references = new References<string>("target");
            bool noneCalled = false;

            // Act
            bool matched = references.IfNone((string index) => { noneCalled = true; return index; }, "input", out string? output);

            // Assert
            Assert.False(matched);
            Assert.False(noneCalled);
            Assert.Null(output);
        }

        [Fact]
        public void Match_WhenHasSomeIsTrue_ShouldInvokeSome()
        {
            // Arrange
            Selection<string> selection = new References<string>("target");
            bool someCalled = false;
            bool noneCalled = false;

            // Act
            selection.Match(() => { someCalled = true; }, () => { noneCalled = true; });

            // Assert
            Assert.True(someCalled);
            Assert.False(noneCalled);
        }

        [Fact]
        public void Match_WhenHasSomeIsFalse_ShouldInvokeNone()
        {
            // Arrange
            Selection<string> selection = new References<string>();
            bool someCalled = false;
            bool noneCalled = false;

            // Act
            selection.Match(() => { someCalled = true; }, () => { noneCalled = true; });

            // Assert
            Assert.False(someCalled);
            Assert.True(noneCalled);
        }

        [Fact]
        public void MatchWithInput_WhenHasSomeIsTrue_ShouldInvokeSome()
        {
            // Arrange
            Selection<string> selection = new References<string>("target");
            bool someCalled = false;
            bool noneCalled = false;

            // Act
            selection.Match((string i) => someCalled = true, (string i) => noneCalled = true, "input");

            // Assert
            Assert.True(someCalled);
            Assert.False(noneCalled);
        }

        [Fact]
        public void MatchWithInput_WhenHasSomeIsFalse_ShouldInvokeNone()
        {
            // Arrange
            Selection<string> selection = new References<string>();
            bool someCalled = false;
            bool noneCalled = false;

            // Act
            selection.Match((string i) => someCalled = true, (string i) => noneCalled = true, "input");

            // Assert
            Assert.False(someCalled);
            Assert.True(noneCalled);
        }

        [Fact]
        public void Match_WhenMultipleTargets_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>(["a", "b", "c"]);
            int count = 0;

            // Act
            references.Match((string t) => count++, () => { });

            // Assert
            Assert.Equal(3, count);
        }

        [Fact]
        public void MatchWithAction_WhenMultipleTargets_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>(["a", "b", "c"]);
            int count = 0;

            // Act
            references.Match(() => { count++; }, () => { });

            // Assert
            Assert.Equal(3, count);
        }

        [Fact]
        public void MatchWithInput_WhenMultipleTargets_ShouldIterateAll()
        {
            // Arrange
            References<string> references = new References<string>(["a", "b", "c"]);
            int count = 0;

            // Act
            references.Match((string t, string index) => count++, (string index) => { }, "input");

            // Assert
            Assert.Equal(3, count);
        }
    }
}
