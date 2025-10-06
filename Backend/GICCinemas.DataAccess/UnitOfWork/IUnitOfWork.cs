using GICCinemas.DataAccess.Repositories;

namespace GICCinemas.DataAccess.UnitOfWork
{
    public interface IUnitOfWork : System.IDisposable
    {
        IBookingRepository Bookings { get; }
        IMovieRepository Movies { get; }
        Task<int> SaveChangesAsync();
    }
}
