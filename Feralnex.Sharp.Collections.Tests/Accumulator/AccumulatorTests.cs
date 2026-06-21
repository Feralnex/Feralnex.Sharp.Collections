using Feralnex.Sharp.Extensions;
using System;
using Xunit;

namespace Feralnex.Sharp.Collections.Tests
{
    public class AccumulatorTests
    {
        [Fact]
        public void DefaultConstructor_WhenCalled_ShouldInitializeWithDefaultValues()
        {
            // Arrange & Act
            Accumulator accumulator = new Accumulator();

            // Assert
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.False(accumulator.InBigEndian);
        }

        [Fact]
        public void Constructor_WhenSegmentSizeProvided_ShouldInitializeEmpty()
        {
            // Arrange & Act
            Accumulator accumulator = new Accumulator(segmentSize: 32);

            // Assert
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.False(accumulator.InBigEndian);
        }

        [Fact]
        public void Constructor_WhenBigEndian_ShouldSetEndianness()
        {
            // Arrange & Act
            Accumulator accumulator = new Accumulator(inBigEndian: true);

            // Assert
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.True(accumulator.InBigEndian);
        }

        [Fact]
        public void Constructor_WhenBytesProvided_ShouldInitializeWithData()
        {
            // Arrange
            byte[] bytes = [0x01, 0x02, 0x03];

            // Act
            Accumulator accumulator = new Accumulator(bytes, segmentSize: 16);

            // Assert
            Assert.Equal(3, accumulator.UnreadCount);
        }

        [Fact]
        public void Add_WhenBytesAdded_ShouldIncreaseUnreadCount()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);

            // Act
            accumulator.Add([0x0A, 0x0B, 0x0C, 0x0D]);

            // Assert
            Assert.Equal(4, accumulator.UnreadCount);
        }

        [Fact]
        public void Add_WhenBytesAddedMultipleTimes_ShouldAccumulateCount()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);

            // Act
            accumulator.Add([0x01, 0x02]);
            accumulator.Add([0x03, 0x04]);

            // Assert
            Assert.Equal(4, accumulator.UnreadCount);
        }

        [Fact]
        public void TryGetDataLength_WhenInsufficientBytes_ShouldReturnFalse()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add([0x01, 0x02]);

            // Act
            bool succeeded = accumulator.TryGetDataLength(out int length);

            // Assert
            Assert.False(succeeded);
            Assert.Equal(0, length);
        }

        [Fact]
        public void TryGetDataLength_WhenDataAvailable_ShouldReturnLength()
        {
            // Arrange
            int dataLength = 7;
            byte[] message = [.. dataLength.AsBytes(), .. new byte[dataLength]];
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add(message);

            // Act
            bool succeeded = accumulator.TryGetDataLength(out int length);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(dataLength, length);
        }

        [Fact]
        public void TryGetDataLength_WhenDataAvailable_ShouldNotConsumeBytes()
        {
            // Arrange
            int dataLength = 5;
            byte[] message = [.. dataLength.AsBytes(), .. new byte[dataLength]];
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add(message);

            // Act
            accumulator.TryGetDataLength(out _);

            // Assert
            Assert.Equal(message.Length, accumulator.UnreadCount);
        }

        [Fact]
        public void ContainsCompleteData_WhenNoBytes_ShouldReturnFalse()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);

            // Act
            bool containsComplete = accumulator.ContainsCompleteData();

            // Assert
            Assert.False(containsComplete);
        }

        [Fact]
        public void ContainsCompleteData_WhenInsufficientBytes_ShouldReturnFalse()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add([0x01, 0x02]);

            // Act
            bool containsComplete = accumulator.ContainsCompleteData();

            // Assert
            Assert.False(containsComplete);
        }

        [Fact]
        public void ContainsCompleteData_WhenPartialMessage_ShouldReturnFalse()
        {
            // Arrange
            int dataLength = 10;
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add([.. dataLength.AsBytes(), .. new byte[5]]);

            // Act
            bool containsComplete = accumulator.ContainsCompleteData();

            // Assert
            Assert.False(containsComplete);
        }

        [Fact]
        public void ContainsCompleteData_WhenCompleteMessage_ShouldReturnTrue()
        {
            // Arrange
            int dataLength = 5;
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add([.. dataLength.AsBytes(), .. new byte[dataLength]]);

            // Act
            bool containsComplete = accumulator.ContainsCompleteData();

            // Assert
            Assert.True(containsComplete);
        }

        [Fact]
        public void TryExtractData_WhenNoBytes_ShouldReturnFalse()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            Span<byte> destination = stackalloc byte[16];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.False(succeeded);
            Assert.Equal(0, accumulator.UnreadCount);
        }

        [Fact]
        public void TryExtractData_WhenIncompleteMessage_ShouldReturnFalse()
        {
            // Arrange
            int dataLength = 10;
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add([.. dataLength.AsBytes(), .. new byte[3]]);
            Span<byte> destination = stackalloc byte[3];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.False(succeeded);
            Assert.Equal(7, accumulator.UnreadCount);
        }

        [Fact]
        public void TryExtractData_WhenDestinationTooSmall_ShouldReturnFalse()
        {
            // Arrange
            int dataLength = 10;
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add([.. dataLength.AsBytes(), .. new byte[dataLength]]);
            Span<byte> destination = stackalloc byte[4];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.False(succeeded);
            Assert.Equal(14, accumulator.UnreadCount);
        }

        [Fact]
        public void TryExtractData_WhenCompleteMessage_ShouldExtractData()
        {
            // Arrange
            byte[] payload = [0x41, 0x42, 0x43, 0x44, 0x45];
            int payloadLength = payload.Length;
            byte[] message = [.. payloadLength.AsBytes(), .. payload];
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add(message);
            Span<byte> destination = stackalloc byte[payload.Length];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.Equal(payload[0], destination[0]);
            Assert.Equal(payload[1], destination[1]);
            Assert.Equal(payload[2], destination[2]);
            Assert.Equal(payload[3], destination[3]);
            Assert.Equal(payload[4], destination[4]);
        }

        [Fact]
        public void TryExtractData_WhenCompleteMessage_ShouldConsumeOnlyExtractedBytes()
        {
            // Arrange
            byte[] payload = [0x41, 0x42, 0x43];
            byte[] additional = [0xFF, 0xFE];
            byte[] message = [.. BitConverter.GetBytes(payload.Length), .. payload, .. additional];
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add(message);
            Span<byte> destination = stackalloc byte[3];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(2, accumulator.UnreadCount);
        }

        [Fact]
        public void TryExtractData_WhenMultipleMessages_ShouldExtractSequentially()
        {
            // Arrange
            byte[] payload1 = [0x01, 0x02];
            byte[] payload2 = [0x03, 0x04, 0x05];
            byte[] message = [.. BitConverter.GetBytes(payload1.Length), .. payload1,
                              .. BitConverter.GetBytes(payload2.Length), .. payload2];
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add(message);
            Span<byte> destination1 = stackalloc byte[2];
            Span<byte> destination2 = stackalloc byte[3];

            // Act
            bool firstSucceeded = accumulator.TryExtractData(destination1);
            bool secondSucceeded = accumulator.TryExtractData(destination2);

            // Assert
            Assert.True(firstSucceeded);
            Assert.Equal(0x01, destination1[0]);
            Assert.Equal(0x02, destination1[1]);

            Assert.True(secondSucceeded);
            Assert.Equal(0x03, destination2[0]);
            Assert.Equal(0x04, destination2[1]);
            Assert.Equal(0x05, destination2[2]);

            Assert.Equal(0, accumulator.UnreadCount);
        }

        [Fact]
        public void TryExtractData_WhenBigEndian_ShouldExtractCorrectly()
        {
            // Arrange
            int dataLength = 4;
            byte[] lengthPrefix = [(byte)(dataLength >> 24), (byte)(dataLength >> 16),
                                   (byte)(dataLength >> 8), (byte)dataLength];
            byte[] payload = [0xAA, 0xBB, 0xCC, 0xDD];
            byte[] message = [.. lengthPrefix, .. payload];
            Accumulator accumulator = new Accumulator(inBigEndian: true, segmentSize: 16);
            accumulator.Add(message);
            Span<byte> destination = stackalloc byte[payload.Length];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.True(succeeded);
            Assert.True(accumulator.InBigEndian);
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.Equal(payload[0], destination[0]);
            Assert.Equal(payload[1], destination[1]);
            Assert.Equal(payload[2], destination[2]);
            Assert.Equal(payload[3], destination[3]);
        }

        [Fact]
        public void TryExtractData_WhenLargeData_ShouldExtractCorrectly()
        {
            // Arrange
            byte[] payload = new byte[32];
            for (int index = 0; index < payload.Length; index++)
                payload[index] = (byte)index;

            byte[] message = [.. BitConverter.GetBytes(payload.Length), .. payload];
            Accumulator accumulator = new Accumulator(segmentSize: 64);
            accumulator.Add(message);
            Span<byte> destination = stackalloc byte[payload.Length];

            // Act
            bool succeeded = accumulator.TryExtractData(destination);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(0, accumulator.UnreadCount);

            for (int index = 0; index < payload.Length; index++)
                Assert.Equal(payload[index], destination[index]);
        }

        [Fact]
        public void Constructor_WhenBytesAndBigEndian_ShouldInitializeWithData()
        {
            // Arrange
            byte[] bytes = [0x01, 0x02, 0x03];

            // Act
            Accumulator accumulator = new Accumulator(bytes, inBigEndian: true);

            // Assert
            Assert.True(accumulator.InBigEndian);
            Assert.Equal(3, accumulator.UnreadCount);
        }

        [Fact]
        public void Constructor_WhenFullParameters_ShouldInitializeWithData()
        {
            // Arrange
            byte[] bytes = [0x01, 0x02, 0x03, 0x04];

            // Act
            Accumulator accumulator = new Accumulator(bytes, segmentSize: 32, inBigEndian: true);

            // Assert
            Assert.True(accumulator.InBigEndian);
            Assert.Equal(4, accumulator.UnreadCount);
        }

        [Fact]
        public void Add_WhenDataExceedsSegmentSize_ShouldEnqueueToMultipleSegments()
        {
            // Arrange
            byte[] payload = new byte[80];
            for (int index = 0; index < payload.Length; index++)
                payload[index] = (byte)index;

            byte[] message = [.. BitConverter.GetBytes(payload.Length), .. payload];
            Accumulator accumulator = new Accumulator(segmentSize: 64);

            // Act
            accumulator.Add(message);

            // Assert — Enqueue succeeded across multiple segments
            Assert.Equal(message.Length, accumulator.UnreadCount);

            // TryGetDataLength peeks only 4 bytes (always in first segment)
            Assert.True(accumulator.TryGetDataLength(out int length));
            Assert.Equal(payload.Length, length);

            // ContainsCompleteData peeks only 4 bytes in first segment
            Assert.True(accumulator.ContainsCompleteData());
        }

        [Fact]
        public void ContainsCompleteData_WhenDataSpansMultipleSegments_ShouldReturnTrue()
        {
            // Arrange
            byte[] payload = new byte[80];
            byte[] message = [.. BitConverter.GetBytes(payload.Length), .. payload];
            Accumulator accumulator = new Accumulator(segmentSize: 64);
            accumulator.Add(message);

            // Act
            bool containsComplete = accumulator.ContainsCompleteData();

            // Assert
            Assert.True(containsComplete);
            Assert.Equal(message.Length, accumulator.UnreadCount);
        }

        [Fact]
        public void Add_WhenDataExceedsSegmentSize_ShouldIncreaseUnreadCount()
        {
            // Arrange
            int segmentSize = 16;
            Accumulator accumulator = new Accumulator(segmentSize);

            // Act
            accumulator.Add(new byte[segmentSize + 1]);

            // Assert
            Assert.Equal(segmentSize + 1, accumulator.UnreadCount);
        }

        [Fact]
        public void AddAndExtract_WhenMultipleWritesWrapSegment_ShouldPreserveData()
        {
            // Arrange
            int segmentSize = 16;
            Accumulator accumulator = new Accumulator(segmentSize);
            byte[] payload1 = [0x41, 0x42, 0x43];
            byte[] payload2 = [0x44, 0x45];

            // Act & Assert — write message 1 (len=3 → 7 bytes)
            accumulator.Add([.. BitConverter.GetBytes(payload1.Length), .. payload1]);
            Assert.Equal(7, accumulator.UnreadCount);

            // Extract message 1 — advances head within the segment
            Span<byte> dest1 = stackalloc byte[3];
            Assert.True(accumulator.TryExtractData(dest1));
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.Equal(payload1[0], dest1[0]);
            Assert.Equal(payload1[1], dest1[1]);
            Assert.Equal(payload1[2], dest1[2]);

            // Write message 2 — partial segment now free, data may wrap
            accumulator.Add([.. BitConverter.GetBytes(payload2.Length), .. payload2]);
            Assert.Equal(6, accumulator.UnreadCount);

            // Extract message 2
            Span<byte> dest2 = stackalloc byte[2];
            Assert.True(accumulator.TryExtractData(dest2));
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.Equal(payload2[0], dest2[0]);
            Assert.Equal(payload2[1], dest2[1]);
        }

        [Fact]
        public void TryGetDataLength_WhenQueueHasExactlyLengthPrefixBytes_ShouldReturnLength()
        {
            // Arrange
            int dataLength = 5;
            byte[] message = [.. dataLength.AsBytes(), .. new byte[dataLength]];
            Accumulator accumulator = new Accumulator(segmentSize: 16);
            accumulator.Add(message);

            // Act
            bool succeeded = accumulator.TryGetDataLength(out int length);

            // Assert
            Assert.True(succeeded);
            Assert.Equal(dataLength, length);
        }

        [Fact]
        public void Add_WhenSingleByteAdded_ShouldTrackCount()
        {
            // Arrange
            Accumulator accumulator = new Accumulator(segmentSize: 16);

            // Act
            accumulator.Add([0xFF]);

            // Assert
            Assert.Equal(1, accumulator.UnreadCount);
        }

        [Fact]
        public void AddAndExtract_WhenSegmentWraps_ShouldPreserveData()
        {
            // Arrange — segment size 16
            int segmentSize = 16;
            Accumulator accumulator = new Accumulator(segmentSize);

            // Message A: len=2, payload=2 bytes → 6 bytes (fits at items[0..5])
            byte[] payloadA = [0xA0, 0xA1];
            // Message B: len=2, payload=2 bytes → 6 bytes (fits at items[6..11])
            byte[] payloadB = [0xB0, 0xB1];

            // Pack both messages together = 12 bytes total
            byte[] packed = [.. BitConverter.GetBytes(payloadA.Length), .. payloadA,
                             .. BitConverter.GetBytes(payloadB.Length), .. payloadB];
            accumulator.Add(packed);
            Assert.Equal(12, accumulator.UnreadCount);

            // Extract message A — advances segment head to 6
            Span<byte> destA = stackalloc byte[2];
            Assert.True(accumulator.TryExtractData(destA));
            Assert.Equal(6, accumulator.UnreadCount);
            Assert.Equal(payloadA[0], destA[0]);
            Assert.Equal(payloadA[1], destA[1]);

            // Message C: len=6, payload=6 bytes → 10 bytes
            // Writes starting at tail=12: items[12..15] = first 4 bytes (len prefix)
            // then wraps to items[0..5] = remaining 6 bytes (payload)
            // tail becomes 22, head=6
            byte[] payloadC = [0xC0, 0xC1, 0xC2, 0xC3, 0xC4, 0xC5];
            accumulator.Add([.. BitConverter.GetBytes(payloadC.Length), .. payloadC]);
            Assert.Equal(16, accumulator.UnreadCount);

            // Extract message B (still at head=6, items[6..11]) — non-wrapping read
            Span<byte> destB = stackalloc byte[2];
            Assert.True(accumulator.TryExtractData(destB));
            Assert.Equal(10, accumulator.UnreadCount);
            Assert.Equal(payloadB[0], destB[0]);
            Assert.Equal(payloadB[1], destB[1]);

            // Extract message C (at head=12 → items[12..15] then wraps to items[0..5])
            // This exercises the wrapping read path in Segment.TryRead
            Span<byte> destC = stackalloc byte[6];
            Assert.True(accumulator.TryExtractData(destC));
            Assert.Equal(0, accumulator.UnreadCount);
            Assert.Equal(payloadC[0], destC[0]);
            Assert.Equal(payloadC[1], destC[1]);
            Assert.Equal(payloadC[2], destC[2]);
            Assert.Equal(payloadC[3], destC[3]);
            Assert.Equal(payloadC[4], destC[4]);
            Assert.Equal(payloadC[5], destC[5]);
        }
    }
}
