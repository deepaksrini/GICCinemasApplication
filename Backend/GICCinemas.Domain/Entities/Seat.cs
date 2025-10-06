using System;

namespace GICCinemas.Domain.Entities
{
    public enum SeatStatus
    {
        Available,
        Blocked,
        Booked
    }

    public class Seat
    {
        public Guid MovieId { get; private set; }
        public char Row { get; private set; }
        public int Column { get; private set; }
        public SeatStatus Status { get; private set; }
        public DateTime? BlockedUntil { get; private set; }

        public string SeatNumber => $"{Row}{Column}";

        public Seat(Guid movieId, char row, int column)
        {
            MovieId = movieId;
            Row = row;
            Column = column;
            Status = SeatStatus.Available;
        }

        public bool IsAvailable() =>
            Status == SeatStatus.Available ||
            (Status == SeatStatus.Blocked && BlockedUntil.HasValue && BlockedUntil.Value <= DateTime.UtcNow);

        public void MarkBooked()
        {
            // TODO: when multi-user is enabled uncomment this section
            // if (Status != SeatStatus.Blocked)
            //     throw new InvalidOperationException($"Seat {SeatNumber} must be blocked before booking.");

            Status = SeatStatus.Booked;
            BlockedUntil = null;
        }

        public void Block(TimeSpan duration)
        {
            if (!IsAvailable())
                throw new InvalidOperationException($"Seat {SeatNumber} is not available.");

            Status = SeatStatus.Blocked;
            BlockedUntil = DateTime.UtcNow.Add(duration);
        }

        public void Release()
        {
            if (Status == SeatStatus.Booked)
                throw new InvalidOperationException($"Seat {SeatNumber} is already booked.");

            Status = SeatStatus.Available;
            BlockedUntil = null;
        }
    }
}
