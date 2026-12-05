using Microsoft.EntityFrameworkCore;
using MovieApi.Data;
using MovieApi.Data.Extensions;
using MovieApi.Extensions;
using MovieApi.Middleware;

namespace MovieApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieContext")
                ?? throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            // ===== Tjänster (DI). Allt här måste registreras före builder.Build() =====

            // Databasen
            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));

            // Controllers bor i MovieApi.Presentation, så vi pekar ut den DLL:en åt ASP.NET.
            // ReturnHttpNotAcceptable: svara 406 om klienten ber om ett format vi inte stödjer (t.ex. XML)
            builder.Services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
                .AddApplicationPart(typeof(MovieApi.Presentation.AssemblyReference).Assembly);

            // UnitOfWork, ServiceManager och AutoMapper (se Extensions/ServiceCollectionExtensions.cs)
            builder.Services.AddServiceLayer();

            // Gör att ASP.NET kan skapa ProblemDetails för fel som inte går via vår middleware
            builder.Services.AddProblemDetails();

            builder.Services.AddOpenApi();

            var app = builder.Build();

            // ===== Pipeline. Ordningen spelar roll: anropet passerar uppifrån och ner =====

            // Ytterst: fångar alla exceptions från lagren innanför och svarar med ProblemDetails
            app.UseMiddleware<ExceptionMiddleware>();

            // Fyller i en ProblemDetails för felkoder som saknar body (404 fel adress, 405, 406)
            app.UseStatusCodePages();

            // Bara i Development: OpenAPI-dokumentation och testdata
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