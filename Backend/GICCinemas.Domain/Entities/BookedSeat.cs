using System;

namespace GICCinemas.Domain.Entities
{
    public class BookedSeat
    {
        public string SeatNumber { get; private set; }
        public string BookingId { get; private set; } = string.Empty;
        public DateTime BookedAt { get; private set; }

        public BookedSeat(string seatNumber)
        {
            if (string.IsNullOrWhiteSpace(seatNumber))
                throw new ArgumentException("Seat number cannot be empty.", nameof(seatNumber));

            SeatNumber = seatNumber;
            BookedAt = DateTime.UtcNow;
        }

        public void SetBookingId(string bookingId)
        {
            if (string.IsNullOrEmpty(BookingId))
                BookingId = bookingId;
        }
    }
}
