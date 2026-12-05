namespace MovieApi.Core.DTOs.Shared
{
    public class PaginationMetadata
    {
        public int TotalItems { get; init; }
        public int CurrentPage { get; init; }
        public int TotalPages { get; init; }
        public int PageSize { get; init; }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; init; } = [];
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
