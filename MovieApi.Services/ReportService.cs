using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reports;
using MovieApi.Core.Exceptions;
using MovieApi.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApi.Services
{
    public class ReportService(IUnitOfWork uow) : IReportService
    {
        public Task<IEnumerable<GenrePopularityDto>> GetPopularGenresAsync() => uow.Reports.GetPopularGenresAsync();
        public async Task<MovieReviewCountDto> GetMovieWithMostReviewsAsync()
            => await uow.Reports.GetMovieWithMostReviewsAsync()
               ?? throw new NotFoundException("Det finns inga recensioner än.");
        public Task<IEnumerable<MovieDurationDto>> GetLongestMoviesPerCountryAsync() => uow.Reports.GetLongestMoviesPerCountryAsync();
        public Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync() => uow.Reports.GetMostActiveActorsAsync();
        public Task<IEnumerable<GenreAverageRatingsDto>> GetAverageRatingPerGenreAsync() => uow.Reports.GetAverageRatingPerGenreAsync();
        public Task<IEnumerable<GenreTopMoviesDto>> GetTop5PerGenreAsync() => uow.Reports.GetTop5PerGenreAsync();

    }
}
