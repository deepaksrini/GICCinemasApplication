using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GICCinemas.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace GICCinemas.DataAccess.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly ILogger<BookingRepository> _logger;
        private readonly Dictionary<string, Booking> _bookings = new();
        private int _counter = 1;
        private readonly SemaphoreSlim _lock = new(1, 1);

        public BookingRepository(ILogger<BookingRepository> logger)
        {
            _logger = logger;
        }

        private string GenerateBookingId(int number) => $"GIC{number:D4}";

        public async Task AddAsync(Booking booking)
        {
            if (booking == null) throw new ArgumentNullException(nameof(booking));

            if (string.IsNullOrEmpty(booking.BookingId))
            {
                var number = await GetNextBookingNumber();
                booking.SetBookingId(GenerateBookingId(number));
            }

            _bookings[booking.BookingId] = booking;
            _logger.LogInformation("Booking added: {BookingId}", booking.BookingId);
        }

        public async Task<int> GetNextBookingNumber()
        {
            await _lock.WaitAsync();
            try
            {
                return _counter++;
            }
            finally
            {
                _lock.Release();
            }
        }

        public async Task<Booking?> GetByIdAsync(string bookingId)
        {
            _bookings.TryGetValue(bookingId, out var booking);
            return await Task.FromResult(booking);
        }
    }
}
