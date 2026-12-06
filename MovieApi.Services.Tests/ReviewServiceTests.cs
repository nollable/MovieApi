using AutoMapper;
using Moq;
using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.Entities;
using MovieApi.Core.Exceptions;
using MovieApi.Services;

namespace MovieApi.Services.Tests;

public class ReviewServiceTests
{
    [Fact]
    public async Task CreateAsync_MovieAlreadyHas10Reviews_ThrowsBusinessRuleException()
    {
        // Arrange: en film som är 5 år gammal (alltså inte "gammal") och redan har 10 recensioner
        var movie = new Movie { Id = 1, Title = "John Wick", Year = DateTime.Now.Year - 5 };

        var movieRepo = new Mock<IMovieRepository>();
        movieRepo.Setup(r => r.GetAsync(1)).ReturnsAsync(movie);

        var reviewRepo = new Mock<IReviewRepository>();
        reviewRepo.Setup(r => r.CountByMovieIdAsync(1)).ReturnsAsync(10);

        var uow = new Mock<IUnitOfWork>();
        uow.Setup(u => u.Movies).Returns(movieRepo.Object);
        uow.Setup(u => u.Reviews).Returns(reviewRepo.Object);

        var service = new ReviewService(uow.Object, Mock.Of<IMapper>());
        var dto = new ReviewCreateDto { ReviewerName = "Test", Comment = "Test", Rating = 4 };

        // Act + Assert
        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(1, dto));

        // Och inget ska ha sparats
        reviewRepo.Verify(r => r.Add(It.IsAny<Review>()), Times.Never);
        uow.Verify(u => u.CompleteAsync(), Times.Never);
    }
}