using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Moq;
using GICCinemas.Service.Commands.Movies.CreateMovie;
using GICCinemas.DataAccess.UnitOfWork;
using GICCinemas.Domain.Entities;
using GICCinemas.DataAccess.Repositories;

namespace GICCinemas.Tests.Service.Commands.Movies
{
    public class CreateMovieCommandHandlerTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IMovieRepository> _movieRepoMock;
        private readonly CreateMovieCommandHandler _handler;

        public CreateMovieCommandHandlerTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _movieRepoMock = new Mock<IMovieRepository>();

            // Setup unit of work to return our mocked repo
            _unitOfWorkMock.Setup(u => u.Movies).Returns(_movieRepoMock.Object);

            _handler = new CreateMovieCommandHandler(_unitOfWorkMock.Object);
        }

        [Fact]
        public async Task Handle_ShouldCreateMovie_AndReturnExpectedResult()
        {
            // Arrange
            var command = new CreateMovieCommand
            {
                Title = "Inception",
                Rows = 5,
                SeatsPerRow = 10
            };

            Movie? capturedMovie = null;

            _movieRepoMock
                .Setup(m => m.AddAsync(It.IsAny<Movie>()))
                .Callback<Movie>(m => capturedMovie = m)
                .Returns(Task.CompletedTask);

            _unitOfWorkMock
                .Setup(u => u.SaveChangesAsync())
                .ReturnsAsync(1);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.NotEqual(Guid.Empty, result.MovieId);
            Assert.Equal("Inception", result.Title);
            Assert.Equal(50, result.TotalSeats);

            Assert.NotNull(capturedMovie);
            Assert.Equal(command.Title, capturedMovie!.Name);
            Assert.Equal(command.Rows, capturedMovie.Rows);
            Assert.Equal(command.SeatsPerRow, capturedMovie.Columns);

            _movieRepoMock.Verify(m => m.AddAsync(It.IsAny<Movie>()), Times.Once);
            _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldThrow_WhenUnitOfWorkIsNull()
        {
            // Arrange
            var handler = new CreateMovieCommandHandler(null!);
            var command = new CreateMovieCommand
            {
                Title = "Test",
                Rows = 2,
                SeatsPerRow = 3
            };

            // Act & Assert
            await Assert.ThrowsAsync<NullReferenceException>(() =>
                handler.Handle(command, CancellationToken.None));
        }
    }
}
