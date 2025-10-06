using System;
using System.Collections.Generic;
using System.Linq;
using GICCinemas.Domain.Entities;

namespace GICCinemas.Service.Strategies
{
    public class DefaultSeatSelectionStrategy : ISeatSelectionStrategy
    {
        private readonly IRowProcessingStrategy _rowProcessingStrategy;

        public DefaultSeatSelectionStrategy()
        {
            _rowProcessingStrategy = new BacktoFrontRowProcessingStrategy();
        }

        public List<Seat> SelectSeats(List<Seat> availableSeats, int ticketCount, (char? Row, int? Column)? startPosition = null)
        {
            if (availableSeats == null || !availableSeats.Any() || ticketCount <= 0)
                return new List<Seat>();

            // Group seats by row
            var rows = availableSeats
                .GroupBy(s => s.Row)
                .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Column).ToList());

            return startPosition.HasValue
                ? SelectFromStartPosition(rows, ticketCount, startPosition.Value)
                : SelectDefault(rows, ticketCount);
        }

        private List<Seat> SelectDefault(Dictionary<char, List<Seat>> rows, int ticketCount)
        {
            var orderedRows = _rowProcessingStrategy.GetProcessingOrder(rows.Keys);
            return FillSeatsAcrossRows(rows, orderedRows, ticketCount, null);
        }

        private List<Seat> SelectFromStartPosition(
            Dictionary<char, List<Seat>> rows,
            int ticketCount,
            (char? Row, int? Column) startPosition)
        {
            var selectedSeats = new List<Seat>();
            int remaining = ticketCount;

            if (startPosition.Row.HasValue && startPosition.Column.HasValue &&
                rows.TryGetValue(startPosition.Row.Value, out var rowSeats))
            {
                var seatsInRow = rowSeats
                    .Where(s => s.Column >= startPosition.Column.Value && s.IsAvailable())
                    .OrderBy(s => s.Column)
                    .Take(remaining)
                    .ToList();

                selectedSeats.AddRange(seatsInRow);
                remaining -= seatsInRow.Count;

                var remainingRows = _rowProcessingStrategy
                    .GetProcessingOrder(rows.Keys, startPosition.Row)
                    .ToList();

                if (remaining > 0)
                {
                    selectedSeats.AddRange(FillSeatsAcrossRows(rows, remainingRows, remaining, startPosition.Row.Value));
                }
            }

            return selectedSeats;
        }

        private List<Seat> FillSeatsAcrossRows(
            Dictionary<char, List<Seat>> rows,
            IEnumerable<char> rowOrder,
            int ticketCount,
            char? skipRow = null)
        {
            int remaining = ticketCount;
            var selectedSeats = new List<Seat>();
            var rowQueue = new Queue<char>(rowOrder.Where(r => r != skipRow));

            while (remaining > 0 && rowQueue.Any())
            {
                var row = rowQueue.Dequeue();
                var rowSeats = rows[row].Where(s => s.IsAvailable()).ToList();
                if (!rowSeats.Any()) continue;

                var seatsToTake = PickSeatsMiddle(rowSeats, remaining);
                selectedSeats.AddRange(seatsToTake);
                remaining -= seatsToTake.Count;
            }

            return selectedSeats;
        }

        private List<Seat> PickSeatsMiddle(List<Seat> rowSeats, int remainingTickets)
        {
            if (!rowSeats.Any()) return new List<Seat>();

            // Compute middle dynamically considering gaps
            int firstCol = rowSeats.First().Column;
            int lastCol = rowSeats.Last().Column;
            int middle = (firstCol + lastCol) / 2;

            int startCol = middle - (remainingTickets / 2) + 1;
            startCol = Math.Max(startCol, firstCol);

            return rowSeats
                .Where(s => s.Column >= startCol)
                .OrderBy(s => s.Column)
                .Take(remainingTickets)
                .ToList();
        }
    }
}
