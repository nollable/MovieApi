namespace MovieApi.Core.Entities
{
    public class Country
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // Navigation property för Movies
        public ICollection<Movie> Movies { get; set; } = new List<Movie>();
    }
}
