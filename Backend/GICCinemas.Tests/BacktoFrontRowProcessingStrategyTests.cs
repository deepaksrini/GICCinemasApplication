using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using GICCinemas.Service.Strategies;

namespace GICCinemas.Tests.Service.Strategies
{
    public class BacktoFrontRowProcessingStrategyTests
    {
        [Fact]
        public void GetProcessingOrder_ShouldReturnRowsInAscendingOrder_WhenNoStartRow()
        {
            var strategy = new BacktoFrontRowProcessingStrategy();
            var input = new[] { 'C', 'A', 'B' };

            var result = strategy.GetProcessingOrder(input).ToList();

            Assert.Equal(new[] { 'A', 'B', 'C' }, result);
        }

        [Fact]
        public void GetProcessingOrder_ShouldStartAfterGivenRow_WhenStartRowProvided()
        {
            var strategy = new BacktoFrontRowProcessingStrategy();
            var input = new[] { 'A', 'B', 'C', 'D' };

            var result = strategy.GetProcessingOrder(input, 'B').ToList();

            // Order should start after 'B' → C, D, A, B
            Assert.Equal(new[] { 'C', 'D', 'A', 'B' }, result);
        }

        [Fact]
        public void GetProcessingOrder_ShouldWrapAround_WhenStartRowIsLast()
        {
            var strategy = new BacktoFrontRowProcessingStrategy();
            var input = new[] { 'A', 'B', 'C' };

            var result = strategy.GetProcessingOrder(input, 'C').ToList();

            // 'C' is last, so should return full sorted order
            Assert.Equal(new[] { 'A', 'B', 'C' }, result);
        }

        [Fact]
        public void GetProcessingOrder_ShouldReturnSorted_WhenStartRowNotFound()
        {
            var strategy = new BacktoFrontRowProcessingStrategy();
            var input = new[] { 'B', 'C' };

            var result = strategy.GetProcessingOrder(input, 'Z').ToList();

            Assert.Equal(new[] { 'B', 'C' }, result);
        }

        [Fact]
        public void GetProcessingOrder_ShouldHandleEmptyList()
        {
            var strategy = new BacktoFrontRowProcessingStrategy();

            var result = strategy.GetProcessingOrder(new List<char>()).ToList();

            Assert.Empty(result);
        }
    }
}
