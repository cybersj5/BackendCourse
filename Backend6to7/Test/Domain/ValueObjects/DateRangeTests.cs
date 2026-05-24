using Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace Test.Domain.ValueObjects
{
    public class DateRangeTests
    {
        [Fact]
        public void Constructor_ValidDates_CreatesDateRangeWithCorrectProperties()
        {
            // Arrange
            var start = new DateOnly(2025, 1, 1);
            var end = new DateOnly(2025, 1, 5);

            // Act
            var range = new DateRange(start, end);

            // Assert
            Assert.Equal(start, range.Start);
            Assert.Equal(end, range.End);
        }

        [Fact]
        public void Days_SingleDay_ReturnsOne()
        {
            // Arrange
            var date = new DateOnly(2025, 1, 1);
            var range = new DateRange(date, date);

            // Act
            var days = range.Days;

            // Assert
            Assert.Equal(1, days);
        }

        [Fact]
        public void Days_MultipleDays_ReturnsCorrectCount()
        {
            // Arrange
            var start = new DateOnly(2025, 1, 1);
            var end = new DateOnly(2025, 1, 5); // 1,2,3,4,5 = 5 дней
            var range = new DateRange(start, end);

            // Act
            var days = range.Days;

            // Assert
            Assert.Equal(5, days);
        }

        [Fact]
        public void IsValid_StartBeforeEnd_ReturnsTrue()
        {
            // Arrange
            var start = new DateOnly(2025, 1, 1);
            var end = new DateOnly(2025, 1, 5);
            var range = new DateRange(start, end);

            // Act & Assert
            Assert.True(range.IsValid());
        }

        [Fact]
        public void IsValid_StartEqualsEnd_ReturnsTrue()
        {
            // Arrange
            var date = new DateOnly(2025, 1, 1);
            var range = new DateRange(date, date);

            // Act & Assert
            Assert.True(range.IsValid());
        }

        [Fact]
        public void IsValid_StartAfterEnd_ReturnsFalse()
        {
            // Arrange
            var start = new DateOnly(2025, 1, 5);
            var end = new DateOnly(2025, 1, 1);
            var range = new DateRange(start, end);

            // Act & Assert
            Assert.False(range.IsValid());
        }

        [Fact]
        public void OverlapsWith_NoOverlap_ReturnsFalse()
        {
            // Arrange
            var range1 = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 5));
            var range2 = new DateRange(new DateOnly(2025, 1, 10), new DateOnly(2025, 1, 15));

            // Act & Assert
            Assert.False(range1.OverlapsWith(range2));
            Assert.False(range2.OverlapsWith(range1));
        }

        [Fact]
        public void OverlapsWith_PartialOverlap_ReturnsTrue()
        {
            // Arrange
            var range1 = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 10));
            var range2 = new DateRange(new DateOnly(2025, 1, 5), new DateOnly(2025, 1, 15));

            // Act & Assert
            Assert.True(range1.OverlapsWith(range2));
            Assert.True(range2.OverlapsWith(range1));
        }

        [Fact]
        public void OverlapsWith_FullContainment_ReturnsTrue()
        {
            // Arrange
            var range1 = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 10));
            var range2 = new DateRange(new DateOnly(2025, 1, 3), new DateOnly(2025, 1, 7));

            // Act & Assert
            Assert.True(range1.OverlapsWith(range2));
            Assert.True(range2.OverlapsWith(range1));
        }

        [Fact]
        public void OverlapsWith_EdgeTouch_ReturnsTrue()
        {
            // Arrange
            var range1 = new DateRange(new DateOnly(2025, 1, 1), new DateOnly(2025, 1, 5));
            var range2 = new DateRange(new DateOnly(2025, 1, 5), new DateOnly(2025, 1, 10));

            // Act & Assert
            Assert.True(range1.OverlapsWith(range2));
        }

        [Fact]
        public void Records_ValueEquality_SameDatesAreEqual()
        {
            // Arrange
            var start = new DateOnly(2025, 1, 1);
            var end = new DateOnly(2025, 1, 5);
            var range1 = new DateRange(start, end);
            var range2 = new DateRange(start, end);

            // Act & Assert
            Assert.Equal(range1, range2);
            Assert.True(range1 == range2);
        }
    }
}
