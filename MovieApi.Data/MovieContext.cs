using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MovieApi.Core.Entities;

namespace MovieApi.Data
{
    public class MovieContext(DbContextOptions<MovieContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
    {
        public DbSet<Movie> Movies { get; set; } = default!;
        public DbSet<MovieDetails> MovieDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Actor> Actors { get; set; } = default!;
        public DbSet<Genre> Genres { get; set; } = default!;
        public DbSet<MovieActor> MovieActors { get; set; } = default!;
        public DbSet<Director> Directors { get; set; } = default!;
        public DbSet<Country> Countries { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MovieContext).Assembly);
        }

    }
}