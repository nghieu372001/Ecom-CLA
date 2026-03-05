namespace Ecom.Application.Common.Models
{
    public class PaginationQuery
    {
        private const int MaxPageSize = 100;
        private int _pageSize = 10;

        public int Page { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        // Optional: Sorting
        public string? SortBy { get; set; }
        public string? SortOrder { get; set; } = "asc"; // asc or desc

        // Optional: Search/Filter
        public string? SearchTerm { get; set; }
    }
}