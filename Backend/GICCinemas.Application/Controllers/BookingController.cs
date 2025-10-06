using GICCinemas.Service.Commands.Book;
using GICCinemas.Service.Commands.Seat.SeatSelection;
using GICCinemas.Service.Queries.Book.CheckBooking;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GICCinemas.Application.Controllers
{

[ApiController]
[Route("api/[controller]")]
public class BookingController : ControllerBase
    {
        private readonly IMediator _mediator;

        public BookingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("select-seats")]
        public async Task<IActionResult> SelectSeats([FromBody] SeatSelectionCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPost("book-tickets")]
        public async Task<IActionResult> BookTickets([FromBody] BookTicketCommand command)
        {
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("{bookingId}")]
        public async Task<IActionResult> CheckBooking(string bookingId)
        {
            var result = await _mediator.Send(new CheckBookingQuery { BookingId = bookingId });
            return Ok(result);
        }
    }

}
