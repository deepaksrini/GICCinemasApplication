using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using GICCinemas.Service.Helpers;
using GICCinemas.Service.Commands.Book;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GICCinemas.Service.Handlers.Book
{
    public class BookTicketCommandHandler : IRequestHandler<BookTicketCommand, BookTicketResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<BookTicketCommandHandler> _logger;

        public BookTicketCommandHandler(IUnitOfWork unitOfWork, ILogger<BookTicketCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BookTicketResult> Handle(BookTicketCommand command, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Processing booking for movie {MovieId} and seats: {Seats}",
                command.MovieId, string.Join(", ", command.SeatNumbers));

            // Step 1: Retrieve movie
            var movie = await _unitOfWork.Movies.GetByIdAsync(command.MovieId.ToString());
            if (movie == null || !movie.IsActive)
                throw new InvalidOperationException("Movie not found or inactive.");

            // Step 2: Validate seat numbers exist
            var movieSeats = movie.Seats.Where(s => command.SeatNumbers.Contains(s.SeatNumber)).ToList();
            if (movieSeats.Count != command.SeatNumbers.Count)
            {
                var invalidSeats = command.SeatNumbers.Except(movieSeats.Select(s => s.SeatNumber)).ToList();
                throw new InvalidOperationException($"Invalid seat(s): {string.Join(", ", invalidSeats)}");
            }

            // var notBlocked = movieSeats.Where(s => s.Status != SeatStatus.Blocked).ToList();
            // if (notBlocked.Any())
            // {
            //     var unavailable = string.Join(", ", notBlocked.Select(s => s.SeatNumber));
            //     throw new InvalidOperationException($"Seat(s) {unavailable} are no longer available.");
            // }

            // Step 4: Lock per movie
            var movieLock = MovieLocks.GetLock(movie.MovieId);
            await movieLock.WaitAsync(cancellationToken);
            try
            {
                // Step 5: Mark seats as booked
                foreach (var seat in movieSeats)
                    seat.MarkBooked();

                // Step 6: Create booking record
                var booking = new Booking(movie.MovieId);
                foreach (var seat in movieSeats)
                    booking.AddSeat(new BookedSeat(seat.SeatNumber));

                var bookingNumber = await _unitOfWork.Bookings.GetNextBookingNumber();
                booking.SetBookingId($"GIC{bookingNumber:D4}");
                booking.Confirm();

                await _unitOfWork.Bookings.AddAsync(booking);
                await _unitOfWork.SaveChangesAsync();

                _logger.LogInformation("Booking successful: {BookingId}", booking.BookingId);

                // Step 7: Return result
                return new BookTicketResult
                {
                    BookingId = booking.BookingId,
                    MovieId = movie.MovieId,
                    SeatNumbers = movieSeats.Select(s => s.SeatNumber).ToList(),
                };
            }
            finally
            {
                movieLock.Release();
            }
        }
    }
}
