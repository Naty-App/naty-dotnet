using System.Collections.Generic;

namespace Naty.Core.Models.V3
{
    public class PaginatedResult<T>
    {
        public IEnumerable<T> Data { get; set; }
        public PaginationInfo Pagination { get; set; }
    }

    public class PaginationInfo
    {
        public int Total { get; set; }
        public int Limit { get; set; }
        public int Page { get; set; }
    }
}
