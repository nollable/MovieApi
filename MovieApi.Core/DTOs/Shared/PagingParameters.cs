namespace MovieApi.Core.DTOs.Shared
{
    public class PagingParameters
    {
        private const int MaxPageSize = 100;
        private int page = 1;
        private int pageSize = 10;

        public int Page
        {
            get => page;
            set => page = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 10 : value);
        }
    }
}
