using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.Data.Extensions;
using MovieApi.Extensions;

namespace MovieApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieContext") ?? throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            // Add services to the container.
            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));

            // Controllers bor i MovieApi.Presentation, så vi pekar ut den DLL:en åt ASP.NET
            builder.Services.AddControllers()
                .AddApplicationPart(typeof(MovieApi.Presentation.AssemblyReference).Assembly);

            builder.Services.AddOpenApi();

            // UnitOfWork, ServiceManager och AutoMapper (se Extensions/ServiceCollectionExtensions.cs)
            builder.Services.AddServiceLayer();

            var app = builder.Build();

            // Seed data
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.Services.SeedData();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
