using GICCinemas.Domain.Entities;

namespace GICCinemas.Service.Strategies
{
    public interface ISeatSelectionStrategy
    {
        List<Seat> SelectSeats(List<Seat> availableSeats, int ticketCount, (char? Row, int? Column)? startPosition = null);
    }
}
