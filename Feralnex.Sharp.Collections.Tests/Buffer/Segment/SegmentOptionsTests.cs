using System;
using Xunit;

namespace Feralnex.Sharp.Collections.Tests
{
    public class SegmentOptionsTests
    {
        [Fact]
        public void SegmentOptions_WhenCreated_ShouldHaveDefaultSize()
        {
            // Arrange & Act
            SegmentOptions options = new SegmentOptions();

            // Assert
            Assert.Equal(0, options.Size);
        }

        [Fact]
        public void SegmentOptions_WhenSizeIsSet_ShouldReturnCorrectValue()
        {
            // Arrange & Act
            SegmentOptions options = new SegmentOptions
            {
                Size = 128
            };

            // Assert
            Assert.Equal(128, options.Size);
        }

    }
}
