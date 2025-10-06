using System.Threading.Tasks;
using GICCinemas.Domain.Entities;

namespace GICCinemas.DataAccess.Repositories
{
    public interface IBookingRepository
    {
        Task AddAsync(Booking booking);
        Task<Booking?> GetByIdAsync(string bookingId);
        Task<int> GetNextBookingNumber();  // 👈 Add this
    }
}
