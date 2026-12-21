using MovieApi.Core.Entities;

namespace MovieApi.Service.Contracts
{
    public interface ITokenService
    {
        string CreateToken(ApplicationUser user, IList<string> roles);
    }
}