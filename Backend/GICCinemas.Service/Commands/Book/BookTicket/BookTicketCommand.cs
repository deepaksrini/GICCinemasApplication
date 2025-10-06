using MediatR;
using System;
using System.Collections.Generic;

namespace GICCinemas.Service.Commands.Book
{
    public class BookTicketCommand : IRequest<BookTicketResult>
    {
        public Guid MovieId { get; set; }
        public List<string> SeatNumbers { get; set; } = new();
    }
    public class BookTicketResult
    {
        public string BookingId { get; set; } = string.Empty;
        public Guid MovieId { get; set; }
        public List<string> SeatNumbers  { get; set; } = new();

    }
}
