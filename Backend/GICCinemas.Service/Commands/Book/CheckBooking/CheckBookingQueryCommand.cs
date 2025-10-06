using MediatR;
using System;
using System.Collections.Generic;

namespace GICCinemas.Service.Queries.Book.CheckBooking
{
    public class CheckBookingQuery : IRequest<CheckBookingResult>
    {
        public required string BookingId { get; set; }
    }

    public class CheckBookingResult
    {
        public string BookingId { get; set; } = string.Empty;
        public int Rows { get; set; }
        public int Columns { get; set; }
        public string MovieName { get; set; } = string.Empty;
        public List<string> CurrentBookingSeats { get; set; } = new List<string>();
        public List<string> AllBookedSeats { get; set; } = new List<string>();
        public string Status { get; set; } = string.Empty;
    }

}
