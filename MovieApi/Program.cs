using Asp.Versioning;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using MovieApi.Data;
using MovieApi.Data.Extensions;
using MovieApi.Extensions;
using MovieApi.Middleware;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;
using MovieApi.Core.Entities;

namespace MovieApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var connectionString = builder.Configuration.GetConnectionString("MovieContext")
                ?? throw new InvalidOperationException("Connection string 'MovieContext' not found.");

            // ===== Tjänster (DI). Allt här måste registreras före builder.Build() =====

            // Databasen
            builder.Services.AddDbContext<MovieContext>(options => options.UseSqlServer(connectionString));



            // Identity: användare, roller och lösenordshantering.
            // AddIdentityCore (inte AddIdentity) eftersom vi är ett API med JWT och inte vill ha cookies.
            builder.Services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.Password.RequireDigit = true;           // minst en siffra
                    options.Password.RequireLowercase = true;       // minst en liten bokstav
                    options.Password.RequireUppercase = true;       // minst en stor bokstav
                    options.Password.RequireNonAlphanumeric = true; // minst ett specialtecken, t.ex. !
                    options.Password.RequiredLength = 8;            // minst 8 tecken
                    options.User.RequireUniqueEmail = true;         // två konton kan inte ha samma e-post
                })
                .AddRoles<ApplicationRole>()                        // slå på roller, med vår egen rollklass
                .AddEntityFrameworkStores<MovieContext>();          // spara allt via MovieContext i SQL Server



            // Controllers bor i MovieApi.Presentation, så vi pekar ut den DLL:en åt ASP.NET.
            // ReturnHttpNotAcceptable: svara 406 om klienten ber om ett format vi inte stödjer (t.ex. XML)
            builder.Services.AddControllers(options => options.ReturnHttpNotAcceptable = true)
                .AddApplicationPart(typeof(MovieApi.Presentation.AssemblyReference).Assembly);

            // API-versionering. Anrop utan version hamnar på v1.0, så controllers
            // som saknar [ApiVersion] fortsätter fungera som förut.
            builder.Services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true; // skickar api-supported-versions i svaret
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";           // grupperna heter v1, v2
                options.SubstituteApiVersionInUrl = true;     // {version} ersätts med riktig version i dokumentationen
            });

            // UnitOfWork, ServiceManager och AutoMapper (se Extensions/ServiceCollectionExtensions.cs)
            builder.Services.AddServiceLayer();

            // Gör att ASP.NET kan skapa ProblemDetails för fel som inte går via vår middleware
            builder.Services.AddProblemDetails();

            // Swagger: en sida per version. Grupperna v1 och v2 kommer från AddApiExplorer ovan.
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "Movie API", Version = "v1" });
                options.SwaggerDoc("v2", new OpenApiInfo { Title = "Movie API", Version = "v2" });

                // Versioneringen gör att samma action ibland listas två gånger i samma version.
                // Det är exakt samma metod båda gångerna, så vi säger åt Swagger att ta den första.
                options.ResolveConflictingActions(descriptions => descriptions.First());

                // Läs alla pärmar: MovieApi.Presentation.xml, MovieApi.Core.xml osv.
                foreach (var xmlFile in Directory.GetFiles(AppContext.BaseDirectory, "MovieApi*.xml"))
                    options.IncludeXmlComments(xmlFile);

                // Authorize-knappen: token skickas som Bearer i Authorization-headern
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Klistra in din JWT (utan ordet Bearer)"
                });

                // Skicka med token på alla anrop
                options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
                {
                    [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>()
                });
            });


            // ===== JWT-autentisering och auktorisering =====
            // Hämta JWT-inställningarna från appsettings.json
            var jwtSettings = builder.Configuration.GetSection("JwtSettings");
            var key = Encoding.UTF8.GetBytes(jwtSettings["Secret"]!);

            // Vakten: talar om HUR en inkommande token ska kontrolleras
            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,           // Är passet utfärdat av oss?
                        ValidateAudience = true,         // Är passet till för oss?
                        ValidateLifetime = true,         // Har passet gått ut?
                        ValidateIssuerSigningKey = true, // Är stämpeln äkta?
                        ValidIssuer = jwtSettings["Issuer"],
                        ValidAudience = jwtSettings["Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key)
                    };
                });

            builder.Services.AddAuthorization();

            var app = builder.Build();

            // Visar vilken miljö appen startade i, och därmed vilken appsettings-fil som lästs in
            app.Logger.LogInformation("Kör i miljö: {EnvironmentName}", app.Environment.EnvironmentName);

            // ===== Pipeline. Ordningen spelar roll: anropet passerar uppifrån och ner =====

            // Ytterst: fångar alla exceptions från lagren innanför och svarar med ProblemDetails
            app.UseMiddleware<ExceptionMiddleware>();

            // Fyller i en ProblemDetails för felkoder som saknar body (404 fel adress, 405, 406)
            app.UseStatusCodePages();

            // Bara i Development: OpenAPI-dokumentation och testdata
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
                    options.SwaggerEndpoint("/swagger/v2/swagger.json", "v2");
                });
                app.Services.SeedData();
                await app.Services.SeedIdentityAsync(app.Configuration);
            }


            app.UseAuthentication(); // Vem är du?
            app.UseAuthorization();  // Får du gå in här?

            app.MapControllers();

            await app.RunAsync();
        }
    }
}