using FluentValidation;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using System.Threading;
using System.Threading.Tasks;

namespace GICCinemas.Service.Commands.Seat.SeatSelection
{
    public class SeatSelectionCommandValidator : AbstractValidator<SeatSelectionCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SeatSelectionCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.MovieId)
                .NotEmpty()
                .WithMessage("MovieId cannot be empty.");

            // Validate movie existence
            RuleFor(x => x)
                .MustAsync(MovieExists)
                .WithMessage("MovieId does not exist.");

            // Validate seat availability ONLY if movie exists
            RuleFor(x => x)
                .MustAsync(SeatsAvailable)
                .WithMessage((command, cancellation) =>
                {
                    var availableSeats = _cachedMovie?.GetAvailableSeats().Count ?? 0;
                    return $"Sorry, there are only {availableSeats} seats available.";
                })
                .When(x => _cachedMovie != null);
        }

        // Cached movie object to avoid multiple repository calls
        private Movie? _cachedMovie;

        private async Task<bool> MovieExists(SeatSelectionCommand command, CancellationToken cancellationToken)
        {
            _cachedMovie = await _unitOfWork.Movies.GetByIdAsync(command.MovieId.ToString());
            return _cachedMovie != null;
        }

        private Task<bool> SeatsAvailable(SeatSelectionCommand command, CancellationToken cancellationToken)
        {
            if (_cachedMovie == null)
                return Task.FromResult(false);

            var availableSeats = _cachedMovie.GetAvailableSeats();
            return Task.FromResult(command.NumberOfSeats <= availableSeats.Count);
        }
    }
}
