using FluentValidation;
using GICCinemas.DataAccess.UnitOfWork;
using System.Threading;
using System.Threading.Tasks;

namespace GICCinemas.Service.Commands.Movies.CreateMovie
{
    public class CreateMovieCommandValidator : AbstractValidator<CreateMovieCommand>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMovieCommandValidator(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Movie title cannot be empty")
                .MustAsync(MovieTitleUnique).WithMessage("Movie with this title already exists");

            RuleFor(x => x.Rows)
                .GreaterThan(0).WithMessage("Rows must be greater than 0");

            RuleFor(x => x.SeatsPerRow)
                .GreaterThan(0).WithMessage("SeatsPerRow must be greater than 0");
        }

        private async Task<bool> MovieTitleUnique(string title, CancellationToken cancellationToken)
        {
            return !await _unitOfWork.Movies.ExistsAsync(title);
        }
    }
}
