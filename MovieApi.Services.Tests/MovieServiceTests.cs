using AutoMapper;
using Moq;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.Entities;
using MovieApi.Core.Exceptions;
using MovieApi.Services;

namespace MovieApi.Services.Tests;

public class MovieServiceTests
{
    [Fact]
    public async Task GetMovieAsync_MovieDoesNotExist_ThrowsMovieNotFoundException()
    {
        // Arrange: en fejkad databas där film 99 inte finns
        var movieRepo = new Mock<IMovieRepository>();
        movieRepo.Setup(r => r.GetAsync(99)).ReturnsAsync((Movie?)null);

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.Movies).Returns(movieRepo.Object);

        var service = new MovieService(uow.Object, Mock.Of<IMapper>());

        // Act + Assert: servicen ska trycka på larmknappen
        await Assert.ThrowsAsync<MovieNotFoundException>(() => service.GetMovieAsync(99));
    }
}