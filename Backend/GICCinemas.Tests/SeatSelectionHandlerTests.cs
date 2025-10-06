using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.Extensions.Options;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using GICCinemas.Service.Commands.Seat;
using GICCinemas.Service.Commands.Seat.SeatSelection;
using GICCinemas.Service.Configuration;
using GICCinemas.Service.Strategies;
using GICCinemas.DataAccess.Repositories;

namespace GICCinemas.Tests.Service.Commands.Seat
{
    public class SeatSelectionHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMovieRepository> _movieRepoMock;
        private readonly Mock<ISeatSelectionStrategy> _strategyMock;
        private readonly IOptions<SeatConfig> _seatConfig;
        private readonly SeatSelectionHandler _handler;

        public SeatSelectionHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _movieRepoMock = new Mock<IMovieRepository>();
            _strategyMock = new Mock<ISeatSelectionStrategy>();

            _unitOfWorkMock.Setup(u => u.Movies).Returns(_movieRepoMock.Object);
            _seatConfig = Options.Create(new SeatConfig { BlockDurationMinutes = 5 });

            _handler = new SeatSelectionHandler(
                _unitOfWorkMock.Object,
                _seatConfig,
                _strategyMock.Object
            );
        }

       

        [Fact]
        public async Task Handle_ShouldThrow_WhenMovieNotFound()
        {
            // Arrange
            var command = new SeatSelectionCommand
            {
                MovieId = Guid.NewGuid(),
                NumberOfSeats = 2
            };

            _movieRepoMock.Setup(m => m.GetByIdAsync(It.IsAny<string>()))
                          .ReturnsAsync((Movie)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenInvalidStartSeatFormat()
        {
            // Arrange
            var movieId = Guid.NewGuid();
            var movie = new Movie("BadStartSeat", 3, 5);

            _movieRepoMock.Setup(m => m.GetByIdAsync(movieId.ToString()))
                          .ReturnsAsync(movie);

            var command = new SeatSelectionCommand
            {
                MovieId = movieId,
                NumberOfSeats = 2,
                StartSeat = "BAD" // invalid format
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenNotEnoughSeats()
        {
            // Arrange
            var movieId = Guid.NewGuid();
            var movie = new Movie("Small", 1, 1); // only 1 seat

            _movieRepoMock.Setup(m => m.GetByIdAsync(movieId.ToString()))
                          .ReturnsAsync(movie);

            var command = new SeatSelectionCommand
            {
                MovieId = movieId,
                NumberOfSeats = 2
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _handler.Handle(command, CancellationToken.None)
            );

            Assert.Contains("only 1 seats available", ex.Message);
        }

       
    }
}
