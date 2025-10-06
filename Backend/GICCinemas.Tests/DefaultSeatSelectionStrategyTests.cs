using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using GICCinemas.Service.Strategies;
using GICCinemas.Domain.Entities;

namespace GICCinemas.Tests.Service.Strategies
{
    public class DefaultSeatSelectionStrategyTests
    {
        private readonly Guid _movieId = Guid.NewGuid();

        private List<Seat> GenerateSeats(char row, int count, IEnumerable<int>? unavailable = null)
        {
            var seats = Enumerable.Range(1, count)
                .Select(c => new Seat(_movieId, row, c))
                .ToList();

            if (unavailable != null)
            {
                foreach (var c in unavailable)
                {
                    var seat = seats.FirstOrDefault(s => s.Column == c);
                    seat?.MarkBooked();
                }
            }

            return seats;
        }

        [Fact]
        public void SelectSeats_ShouldReturnEmpty_WhenNoAvailableSeats()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var result = strategy.SelectSeats(new List<Seat>(), 3);
            Assert.Empty(result);
        }

        [Fact]
        public void SelectSeats_ShouldReturnEmpty_WhenTicketCountIsZero()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var seats = GenerateSeats('A', 5);
            var result = strategy.SelectSeats(seats, 0);
            Assert.Empty(result);
        }

       [Fact]
        public void SelectSeats_DefaultSelection_ShouldPickFromFrontToBackRows()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var seats = new List<Seat>();
            seats.AddRange(GenerateSeats('A', 5)); // front
            seats.AddRange(GenerateSeats('B', 5)); // back

            var result = strategy.SelectSeats(seats, 3);

            // Expect from 'A' because rows are ordered ascending
            Assert.All(result, s => Assert.Equal('A', s.Row));
        }


        [Fact]
        public void SelectSeats_StartPosition_ShouldPickFromSameRow_First()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var seats = new List<Seat>();
            seats.AddRange(GenerateSeats('A', 10));
            seats.AddRange(GenerateSeats('B', 10));

            var startPos = ('A', 5);
            var result = strategy.SelectSeats(seats, 3, startPos);

            Assert.Equal(3, result.Count);
            Assert.All(result, s => Assert.Equal('A', s.Row));
            Assert.True(result.All(s => s.Column >= 5));
        }

        [Fact]
        public void SelectSeats_StartPosition_ShouldOverflowToNextRow_WhenNotEnoughSeats()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var seats = new List<Seat>();
            seats.AddRange(GenerateSeats('A', 5, unavailable: new[] { 5 })); // A5 unavailable
            seats.AddRange(GenerateSeats('B', 5));

            var startPos = ('A', 4);
            var result = strategy.SelectSeats(seats, 3, startPos);

            Assert.Equal(3, result.Count);
            Assert.Contains(result, s => s.Row == 'A');
            Assert.Contains(result, s => s.Row == 'B');
        }

        [Fact]
        public void SelectSeats_ShouldSkipUnavailableSeats()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var seats = GenerateSeats('A', 5, unavailable: new[] { 2, 3 });

            var result = strategy.SelectSeats(seats, 2);

            // Should skip 2,3 → pick 4,5
            Assert.Equal(2, result.Count);
            Assert.DoesNotContain(result, s => s.Column == 2 || s.Column == 3);
        }

        [Fact]
        public void SelectSeats_ShouldIgnoreBlockedSeat_WhenNotExpired()
        {
            var strategy = new DefaultSeatSelectionStrategy();
            var seat = new Seat(_movieId, 'A', 1);
            seat.Block(TimeSpan.FromSeconds(10)); // still active
            var seats = new List<Seat> { seat };

            var result = strategy.SelectSeats(seats, 1);

            Assert.Empty(result);
        }
    }
}
