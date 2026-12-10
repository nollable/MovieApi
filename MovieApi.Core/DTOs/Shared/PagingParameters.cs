namespace MovieApi.Core.DTOs.Shared
{
    /// <summary>
    /// Vilken sida som ska hämtas och hur många per sida.
    /// </summary>
    public class PagingParameters
    {
        private const int MaxPageSize = 100;
        private int page = 1;
        private int pageSize = 10;

        /// <summary>Sidnummer. Börjar på 1.</summary>
        public int Page
        {
            get => page;
            set => page = value < 1 ? 1 : value;
        }

        /// <summary>Antal per sida. Standard 10, max 100.</summary>
        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
        }
    }
}
