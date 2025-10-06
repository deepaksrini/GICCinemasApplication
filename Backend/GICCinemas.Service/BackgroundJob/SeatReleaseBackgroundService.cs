using GICCinemas.DataAccess.Repositories;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using GICCinemas.Service.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

public class SeatReleaseBackgroundService : BackgroundService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly SeatConfig _seatConfig;
    private readonly ILogger<SeatReleaseBackgroundService> _logger;

    public SeatReleaseBackgroundService(IUnitOfWork unitOfWork, IServiceScopeFactory scopeFactory, IOptions<SeatConfig> seatConfig, ILogger<SeatReleaseBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _seatConfig = seatConfig.Value;
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
{
    while (!stoppingToken.IsCancellationRequested)
    {
        try
        {
            int releasedCount = 0;
            var movies = await _unitOfWork.Movies.GetAllAsync();
            foreach (var movie in movies)
            {
                var expiredSeats = movie.Seats
                    .Where(s => s.Status == SeatStatus.Blocked && s.BlockedUntil < DateTime.UtcNow)
                    .ToList();

                foreach (var seat in expiredSeats)
                {
                    seat.Release();
                    releasedCount++;
                    _logger.LogInformation("Released expired seat {SeatNumber} for movie {MovieId}", seat.SeatNumber, movie.MovieId);
                }
            }

            if (releasedCount > 0)
                _logger.LogInformation("Total expired seats released: {Count}", releasedCount);

            // Configurable delay
            await Task.Delay(TimeSpan.FromMinutes(_seatConfig.BlockDurationMinutes), stoppingToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in blocked seat cleanup service");
        }
    }
}
}
