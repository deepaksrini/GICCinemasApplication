
using GICCinemas.DataAccess.Repositories;
using Microsoft.Extensions.Logging;

namespace GICCinemas.DataAccess.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ILoggerFactory _loggerFactory;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMovieRepository _movieRepository;

        public UnitOfWork(ILoggerFactory loggerFactory)
        {
            _loggerFactory = loggerFactory;
            _bookingRepository = new BookingRepository(_loggerFactory.CreateLogger<BookingRepository>());
            _movieRepository = new MovieRepository(_loggerFactory.CreateLogger<MovieRepository>());
        }

        public IBookingRepository Bookings => _bookingRepository;
        public IMovieRepository Movies => _movieRepository;

public async Task<int> SaveChangesAsync()
{
    await Task.CompletedTask;
    return 1;
}

public void Dispose()
{
    // No-op
}

    }
}
