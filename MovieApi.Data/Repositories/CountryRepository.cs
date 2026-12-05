using MovieApi.Core.DomainContracts;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Data.Repositories
{
    public class CountryRepository(MovieContext context) : ICountryRepository
    {
        public async Task<bool> AnyAsync(int id) => await context.Countries.AnyAsync(c => c.Id == id);
    }
}
