namespace MovieApi.Core.DomainContracts
{
    public interface IDirectorRepository { Task<bool> AnyAsync(int id); }
}
