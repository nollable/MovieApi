using AutoMapper;
using MovieApi.Core.DTOs.Actors;
using MovieApi.Core.DTOs.Movies;
using MovieApi.Core.DTOs.Reviews;
using MovieApi.Core.Entities;

namespace MovieApi.Data 
{ 

    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            // Actors
            CreateMap<Actor, ActorDto>();
            CreateMap<ActorCreateDto, Actor>();
            CreateMap<ActorUpdateDto, Actor>();
            CreateMap<MovieActorCreateDto, MovieActor>();

            // Reviews
            CreateMap<Review, ReviewDto>();
            CreateMap<ReviewCreateDto, Review>();

            // Movie -> DTO
            CreateMap<Movie, MovieDto>()
                .ForMember(d => d.Director, o => o.MapFrom(s => s.Director.Name))
                .ForMember(d => d.Country, o => o.MapFrom(s => s.Country.Name))
                .ForMember(d => d.Genres, o => o.MapFrom(s => s.Genres.Select(g => g.Name)));

            CreateMap<Movie, MovieDetailDto>()
                .ForMember(d => d.Director, o => o.MapFrom(s => s.Director.Name))
                .ForMember(d => d.Country, o => o.MapFrom(s => s.Country.Name))
                .ForMember(d => d.Genres, o => o.MapFrom(s => s.Genres.Select(g => g.Name)))
                .ForMember(d => d.Synopsis, o => o.MapFrom(s => s.MovieDetails != null ? s.MovieDetails.Synopsis : string.Empty))
                .ForMember(d => d.Language, o => o.MapFrom(s => s.MovieDetails != null ? s.MovieDetails.Language : string.Empty))
                .ForMember(d => d.Budget, o => o.MapFrom(s => s.MovieDetails != null ? s.MovieDetails.Budget : 0m))
                .ForMember(d => d.Actors, o => o.MapFrom(s => s.MovieActors));
            // Reviews mappas automatiskt: samma namn + det finns en Review -> ReviewDto-karta

            CreateMap<MovieActor, MovieActorDto>()
                .ForMember(d => d.Name, o => o.MapFrom(s => s.Actor.Name))
                .ForMember(d => d.BirthYear, o => o.MapFrom(s => s.Actor.BirthYear));

            // DTO -> Movie (genrer och detaljer sköts för hand i servicen)
            CreateMap<MovieCreateDto, Movie>()
                .ForMember(d => d.Genres, o => o.Ignore())
                .ForMember(d => d.MovieDetails, o => o.Ignore());

            CreateMap<MovieUpdateDto, Movie>()
                .ForMember(d => d.Genres, o => o.Ignore())
                .ForMember(d => d.MovieDetails, o => o.Ignore());

            // PATCH: entitet -> DTO (MovieDetails plattas ut)
            CreateMap<Movie, MoviePatchDto>()
                .ForMember(d => d.Synopsis, o => o.MapFrom(s => s.MovieDetails != null ? s.MovieDetails.Synopsis : string.Empty))
                .ForMember(d => d.Language, o => o.MapFrom(s => s.MovieDetails != null ? s.MovieDetails.Language : string.Empty))
                .ForMember(d => d.Budget, o => o.MapFrom(s => s.MovieDetails != null ? s.MovieDetails.Budget : 0m));

            // PATCH: DTO -> entitet (bara Title, Year, Duration; MovieDetails sätts för hand i servicen)
            CreateMap<MoviePatchDto, Movie>();
        }
    }
}