using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using GICCinemas.Service.Strategies;
using MediatR;
using Microsoft.Extensions.Options;
using GICCinemas.Service.Configuration;
using GICCinemas.Service.Commands.Seat.SeatSelection;

namespace GICCinemas.Service.Commands.Seat
{
    public class SeatSelectionHandler : IRequestHandler<SeatSelectionCommand, SeatSelectionResult>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly SeatConfig _seatConfig;
        private readonly ISeatSelectionStrategy _seatSelectionStrategy;

        private static readonly ConcurrentDictionary<Guid, SemaphoreSlim> MovieLocks = new();

        public SeatSelectionHandler(
            IUnitOfWork unitOfWork,
            IOptions<SeatConfig> seatConfig,
            ISeatSelectionStrategy seatSelectionStrategy)
        {
            _unitOfWork = unitOfWork;
            _seatConfig = seatConfig.Value;
            _seatSelectionStrategy = seatSelectionStrategy;
        }

        public async Task<SeatSelectionResult> Handle(SeatSelectionCommand command, CancellationToken cancellationToken)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(command.MovieId.ToString());
            if (movie == null)
                throw new InvalidOperationException("Movie not found");
            var blockedSeatList = movie.Seats.FindAll(s => s.Status == SeatStatus.Blocked).ConvertAll(s => s.SeatNumber);
            var movieLock = MovieLocks.GetOrAdd(movie.MovieId, _ => new SemaphoreSlim(1, 1));
            await movieLock.WaitAsync(cancellationToken);

            try
            {
                var availableSeats = movie.GetAvailableSeats();

                if (availableSeats.Count < command.NumberOfSeats)
                    throw new InvalidOperationException($"Sorry, there are only {availableSeats.Count} seats available.");

                // Parse StartSeat (e.g., A001, B012)
                (char Row, int Column)? startPosition = null;
                if (!string.IsNullOrEmpty(command.StartSeat))
                {
                    char row = command.StartSeat[0];
                    string columnPart = command.StartSeat.Substring(1);
                    if (!int.TryParse(columnPart, out int column))
                        throw new InvalidOperationException($"Invalid StartSeat format: {command.StartSeat}");
                    startPosition = (row, column);
                }

                // Select seats using strategy
                var selectedSeats = _seatSelectionStrategy.SelectSeats(
                    availableSeats,
                    command.NumberOfSeats,
                    startPosition
                );

                if (selectedSeats.Count < command.NumberOfSeats)
                    throw new InvalidOperationException($"Sorry, select seat within valid range.");

                // Block selected seats temporarily future based on user
                // var blockUntil = TimeSpan.FromMinutes(_seatConfig.BlockDurationMinutes);
                // foreach (var seat in selectedSeats)
                //     seat.Block(blockUntil);

                await _unitOfWork.SaveChangesAsync();

                return new SeatSelectionResult
                {
                    MovieId = command.MovieId,
                    SelectedSeats = selectedSeats.Select(s => s.SeatNumber).ToList(),
                    BookedSeats = movie.Seats.FindAll(s => s.Status == SeatStatus.Booked).ConvertAll(s => s.SeatNumber),
                    BlockedSeats = blockedSeatList
                };
            }
            finally
            {
                movieLock.Release();
            }
        }
    }
}
