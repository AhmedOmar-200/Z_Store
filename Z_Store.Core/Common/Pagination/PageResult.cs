namespace Z_Store.Core.Common.Pagination
{
    public class PageResult <T>
    {
        public PageResult()
        {
            Records = new List<T>();
        }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalRecords { get; set; }
        public int TotalPages { get; set; }

        public List<T> Records { get; set; }

        public bool HasPrev => PageNumber > 1;
        public bool HasNext => PageNumber < TotalPages;
    }
}
