using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GICCinemas.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GICCinemas.DataAccess.Repositories
{
    public class MovieRepository : IMovieRepository
    {
        private readonly ILogger<MovieRepository> _logger;

        private readonly ConcurrentDictionary<Guid, Movie> _moviesById = new();
        private readonly ConcurrentDictionary<string, Guid> _titleToId = new(StringComparer.OrdinalIgnoreCase);

        public MovieRepository(ILogger<MovieRepository> logger)
        {
            _logger = logger;
        }

        public Task AddAsync(Movie movie)
        {
            if (movie == null)
                throw new ArgumentNullException(nameof(movie));

            if (_titleToId.ContainsKey(movie.Name))
                throw new InvalidOperationException($"Movie with title '{movie.Name}' already exists.");

            _moviesById[movie.MovieId] = movie;
            _titleToId[movie.Name] = movie.MovieId;

            _logger.LogInformation("Added movie {Title} ({Id})", movie.Name, movie.MovieId);
            return Task.CompletedTask;
        }

        public Task<Movie?> GetByIdAsync(string movieId)
        {
            if (!Guid.TryParse(movieId, out var id))
                throw new ArgumentException("Invalid movie ID format.", nameof(movieId));

            _moviesById.TryGetValue(id, out var movie);
            return Task.FromResult(movie);
        }
        public async Task<IEnumerable<Movie>> GetAllAsync()
        {
            await Task.CompletedTask;
            return _moviesById.Values.ToList();
        }
        public Task<bool> ExistsAsync(string title)
        {
            return Task.FromResult(_titleToId.ContainsKey(title));
        }
    }
}
