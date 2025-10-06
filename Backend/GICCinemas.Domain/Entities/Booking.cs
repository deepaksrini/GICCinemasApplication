using System;
using System.Collections.Generic;

namespace GICCinemas.Domain.Entities
{
    public enum BookingStatus
    {
        Pending,
        Confirmed,
        Cancelled
    }

 public class Booking
{
    public string BookingId { get; private set; }
    public Guid MovieId { get; private set; }
    public List<BookedSeat> BookedSeats { get; private set; } = new();
    public BookingStatus Status { get; private set; }

    public Booking(Guid movieId)
    {
        BookingId = string.Empty; // Repository will assign GIC0001 style ID
        MovieId = movieId;
        Status = BookingStatus.Pending;
    }

    public void SetBookingId(string bookingId)
    {
        if (string.IsNullOrEmpty(BookingId))
        {
            BookingId = bookingId;
            // Update BookingId in all booked seats
            foreach (var seat in BookedSeats)
                seat.SetBookingId(bookingId);
        }
    }
    

    public void AddSeat(BookedSeat seat)
        {
            if (!string.IsNullOrEmpty(BookingId))
                seat.SetBookingId(BookingId);

            BookedSeats.Add(seat);
        }

    public void Confirm() => Status = BookingStatus.Confirmed;
}
}
