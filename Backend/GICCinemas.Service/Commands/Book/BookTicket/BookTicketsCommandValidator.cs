using FluentValidation;
using GICCinemas.DataAccess.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;

namespace GICCinemas.Service.Commands.Book
{
    public class BookTicketCommandValidator : AbstractValidator<BookTicketCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookTicketCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.MovieId)
                .NotEmpty().WithMessage("MovieId cannot be empty")
                .MustAsync(MovieExists).WithMessage("MovieId does not exist");

            RuleFor(x => x.SeatNumbers)
                .NotEmpty().WithMessage("At least one seat must be selected");

            RuleFor(x => x.SeatNumbers.Count)
                .GreaterThan(0).WithMessage("Number of tickets must be greater than 0");
        }

        private async Task<bool> MovieExists(Guid movieId, CancellationToken cancellationToken)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(movieId.ToString());
            return movie != null;
        }
    }
}
