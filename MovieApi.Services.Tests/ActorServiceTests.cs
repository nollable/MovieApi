using AutoMapper;
using Moq;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.Entities;
using MovieApi.Core.Exceptions;
using MovieApi.Services;

namespace MovieApi.Services.Tests;

public class ActorServiceTests
{
    [Fact]
    public async Task AddToMovieAsync_ActorAlreadyInMovie_ThrowsConflictException()
    {
        // Arrange: filmen och skådespelaren finns, och skådespelaren är redan med
        var movieRepo = new Mock<IMovieRepository>();
        movieRepo.Setup(r => r.GetAsync(1)).ReturnsAsync(new Movie { Id = 1, Title = "The Matrix", Year = 1999 });

        var actorRepo = new Mock<IActorRepository>();
        actorRepo.Setup(r => r.AnyAsync(2)).ReturnsAsync(true);
        actorRepo.Setup(r => r.IsInMovieAsync(1, 2)).ReturnsAsync(true);

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.Movies).Returns(movieRepo.Object);
        uow.Setup(u => u.Actors).Returns(actorRepo.Object);

        var service = new ActorService(uow.Object, Mock.Of<IMapper>());
        var dto = new MovieActorCreateDto { ActorId = 2, Role = "Neo" };

        // Act + Assert
        await Assert.ThrowsAsync<ConflictException>(() => service.AddToMovieAsync(1, dto));

        actorRepo.Verify(r => r.AddToMovie(It.IsAny<MovieActor>()), Times.Never);
    }
}