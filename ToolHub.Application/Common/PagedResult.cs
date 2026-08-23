using System;
using System.Collections.Generic;
using System.Text;

namespace ToolHub.Application.Common
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = default!;
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
