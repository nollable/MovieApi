namespace MovieApi.Core.DTOs.Shared
{
    /// <summary>
    /// Information om sidindelningen.
    /// </summary>
    public class PaginationMetadata
    {
        /// <summary>Totalt antal träffar, på alla sidor.</summary>
        public int TotalItems { get; init; }
        /// <summary>Sidan som visas.</summary>
        public int CurrentPage { get; init; }
        /// <summary>Totalt antal sidor.</summary>
        public int TotalPages { get; init; }
        /// <summary>Antal träffar per sida.</summary>
        public int PageSize { get; init; }
    }

    /// <summary>
    /// En sida med resultat och information om sidindelningen.
    /// </summary>
    public class PagedResult<T>
    {
        /// <summary>Träffarna på den här sidan.</summary>
        public IEnumerable<T> Items { get; init; } = [];
        /// <summary>Information om sidindelningen.</summary>
        public PaginationMetadata Metadata { get; init; } = new();

        // Hjälpmetod så att uträkningen av metadata bara finns på ett ställe
        public static PagedResult<T> Create(IEnumerable<T> items, int totalCount, PagingParameters paging) => new()
        {
            Items = items,
            Metadata = new PaginationMetadata
            {
                TotalItems = totalCount,
                CurrentPage = paging.Page,
                PageSize = paging.PageSize,
                // Avrunda uppåt: 25 filmer / 10 per sida = 3 sidor. (double) så det inte blir heltalsdivision
                TotalPages = (int)Math.Ceiling(totalCount / (double)paging.PageSize)
            }
        };
    }
}
