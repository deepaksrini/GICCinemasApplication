using System.Collections.Generic;
using System.Threading.Tasks;
using GICCinemas.Domain.Entities;

namespace GICCinemas.DataAccess.Repositories
{
    public interface IMovieRepository
    {
        Task AddAsync(Movie movie);
        Task<Movie?> GetByIdAsync(string movieId);
        Task<IEnumerable<Movie>> GetAllAsync();
        Task<bool> ExistsAsync(string title);
    }
}
