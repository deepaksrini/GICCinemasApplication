using MediatR;

namespace GICCinemas.Service.Commands.Movies.CreateMovie
{
    public class CreateMovieCommand : IRequest<CreateMovieResult>
    {
        public string Title { get; set; } = string.Empty;
        public int Rows { get; set; }
        public int SeatsPerRow { get; set; }
    }

    public class CreateMovieResult
    {
        public Guid MovieId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int TotalSeats { get; set; }
    }
}
