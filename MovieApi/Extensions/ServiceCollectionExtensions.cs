using MovieApi.Core.DomainContracts;
using MovieApi.Data;
using MovieApi.Data.Repositories;
using MovieApi.Service.Contracts;
using MovieApi.Services;

namespace MovieApi.Extensions;

// En extension-metod "lägger till" en metod på en klass vi inte äger (IServiceCollection).
// Tack vare "this" kan Program.cs skriva builder.Services.AddServiceLayer();
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddServiceLayer(this IServiceCollection services)
    {
        // Scoped = en instans per HTTP-anrop, samma livslängd som DbContext
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Receptionisten. Kockarna (MovieService osv) behöver inte registreras,
        // ServiceManager skapar dem själv med new + Lazy<T>.
        services.AddScoped<IServiceManager, ServiceManager>();

        // Tillverkar JWT-pass. Egen registrering, den behöver IConfiguration och inte UnitOfWork.
        services.AddScoped<ITokenService, TokenService>();

        // Ger AutoMapper instruktionerna: "leta efter profiler i samma DLL som MapperProfile"
        services.AddAutoMapper(typeof(MapperProfile));

        return services;
    }
}
