using MovieApi.Core.DomainContracts;
using MovieApi.Core.DTOs.Reports;
using MovieApi.Service.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApi.Services
{
    public class ReportService(IUnitOfWork uow) : IReportService
    {
        public Task<IEnumerable<GenrePopularityDto>> GetPopularGenresAsync() => uow.Reports.GetPopularGenresAsync();
        public Task<MovieReviewCountDto?> GetMovieWithMostReviewsAsync() => uow.Reports.GetMovieWithMostReviewsAsync();
        public Task<IEnumerable<MovieDurationDto>> GetLongestMoviesPerCountryAsync() => uow.Reports.GetLongestMoviesPerCountryAsync();
        public Task<IEnumerable<ActorMovieCountDto>> GetMostActiveActorsAsync() => uow.Reports.GetMostActiveActorsAsync();
        public Task<IEnumerable<GenreAverageRatingsDto>> GetAverageRatingPerGenreAsync() => uow.Reports.GetAverageRatingPerGenreAsync();
        public Task<IEnumerable<GenreTopMoviesDto>> GetTop5PerGenreAsync() => uow.Reports.GetTop5PerGenreAsync();

    }
}
