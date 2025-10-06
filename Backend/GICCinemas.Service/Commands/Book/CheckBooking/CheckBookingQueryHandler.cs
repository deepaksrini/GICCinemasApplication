using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;

namespace GICCinemas.Service.Queries.Book.CheckBooking
{
    public class CheckBookingQueryHandler : IRequestHandler<CheckBookingQuery, CheckBookingResult>
{
    private readonly IUnitOfWork _unitOfWork;

    public CheckBookingQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CheckBookingResult> Handle(CheckBookingQuery request, CancellationToken cancellationToken)
    {
        var booking = await _unitOfWork.Bookings.GetByIdAsync(request.BookingId);
        if (booking == null)
            throw new KeyNotFoundException("Booking not found");

        var movie = await _unitOfWork.Movies.GetByIdAsync(booking.MovieId.ToString());
        if (movie == null)
            throw new KeyNotFoundException("Movie not found");

        // Assuming booking.BookedSeats contains only the current booking's seats
        var currentBookingSeats = booking.BookedSeats.Select(bs => bs.SeatNumber).ToList();

            // Fetch all booked seats for the same movie
        var allBookedSeats = movie.Seats.Where(seat => seat.Status == SeatStatus.Booked).Select(seat=> seat.SeatNumber).ToList();


        return new CheckBookingResult
        {
            BookingId = booking.BookingId,
            MovieName = movie.Name,
            Rows = movie.Rows,
            Columns = movie.Columns,
            CurrentBookingSeats = currentBookingSeats ?? new List<string>(),
            AllBookedSeats = allBookedSeats ?? new List<string>(),
            Status = booking.Status.ToString()
        };
    }
}
}
