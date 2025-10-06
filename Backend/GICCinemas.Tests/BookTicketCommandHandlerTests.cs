using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using GICCinemas.Service.Commands.Book;
using GICCinemas.Service.Handlers.Book;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace GICCinemas.Tests.Service.Handlers.Book
{
    public class BookTicketCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<ILogger<BookTicketCommandHandler>> _loggerMock;
        private readonly BookTicketCommandHandler _handler;

        public BookTicketCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _loggerMock = new Mock<ILogger<BookTicketCommandHandler>>();
            _handler = new BookTicketCommandHandler(_unitOfWorkMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_Should_Throw_When_Movie_Not_Found()
        {
            // Arrange
            var command = new BookTicketCommand
            {
                MovieId = Guid.NewGuid(),
                SeatNumbers = new List<string> { "A1", "A2" }
            };

            _unitOfWorkMock.Setup(u => u.Movies.GetByIdAsync(It.IsAny<string>()))
                .ReturnsAsync((Movie)null);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _handler.Handle(command, CancellationToken.None));
        }
    }
}
