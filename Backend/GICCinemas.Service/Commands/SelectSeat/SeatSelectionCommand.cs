using MediatR;
using System.Collections.Generic;

namespace GICCinemas.Service.Commands.Seat.SeatSelection
{
    public class SeatSelectionCommand : IRequest<SeatSelectionResult>
    {
        public Guid MovieId { get; set; }
        public int NumberOfSeats { get; set; }
        public string? StartSeat { get; set; } // optional e.g., "B5"
    }

 public class SeatSelectionResult
    {
        public Guid MovieId { get; set; }

        /// <summary>
        /// Seats allocated to the current user (temporarily blocked for them)
        /// </summary>
        public List<string> SelectedSeats { get; set; } = new();

        /// <summary>
        /// Seats already booked permanently by other users
        /// </summary>
        public List<string> BookedSeats { get; set; } = new();

        /// <summary>
        /// Seats temporarily blocked by other users
        /// </summary>
        public List<string> BlockedSeats { get; set; } = new();
    }
}
