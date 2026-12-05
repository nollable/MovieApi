using MovieApi.Core.DomainContracts;
using Microsoft.EntityFrameworkCore;

namespace MovieApi.Data.Repositories
{
    public class DirectorRepository(MovieContext context) : IDirectorRepository
    {
        public async Task<bool> AnyAsync(int id) => await context.Directors.AnyAsync(d => d.Id == id);
    }
}
