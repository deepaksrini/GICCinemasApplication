using MediatR;
using System.Threading;
using System.Threading.Tasks;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;

namespace GICCinemas.Service.Commands.Movies.CreateMovie
{
    public class CreateMovieCommandHandler : IRequestHandler<CreateMovieCommand, CreateMovieResult>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateMovieCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CreateMovieResult> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
        {
            var movie = new Movie(
                request.Title,
                request.Rows,
                request.SeatsPerRow
            );

            await _unitOfWork.Movies.AddAsync(movie);

            await _unitOfWork.SaveChangesAsync();

            return new CreateMovieResult
            {
                MovieId = movie.MovieId,
                Title = movie.Name,
                TotalSeats = movie.Rows * movie.Columns
            };
        }
    }
}
