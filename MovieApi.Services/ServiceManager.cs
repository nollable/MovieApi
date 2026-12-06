using AutoMapper;
using MovieApi.Core.DomainContracts;
using MovieApi.Service.Contracts;

namespace MovieApi.Services
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<IMovieService> movieService;
        private readonly Lazy<IActorService> actorService;
        private readonly Lazy<IReviewService> reviewService;
        private readonly Lazy<IReportService> reportService;

        public ServiceManager(IUnitOfWork uow, IMapper mapper)
        {
            movieService = new Lazy<IMovieService>(() => new MovieService(uow, mapper));
            actorService = new Lazy<IActorService>(() => new ActorService(uow, mapper));
            reviewService = new Lazy<IReviewService>(() => new ReviewService(uow, mapper));
            reportService = new Lazy<IReportService>(() => new ReportService(uow));
        }

        public IMovieService MovieService => movieService.Value;
        public IActorService ActorService => actorService.Value;
        public IReviewService ReviewService => reviewService.Value;
        public IReportService ReportService => reportService.Value;
    }
}
