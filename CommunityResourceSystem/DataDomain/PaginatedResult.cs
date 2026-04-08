using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataDomain
{
    /// <summary>
    /// Creator: Hunter Jordan
    /// Created: 2026-02-16
    /// Summary: A list of results with the total number of elements,
    ///          page size, page number and number of pages
    ///          used to keep track of a list when paging through it
    /// Last Updated By: Hunter Jordan
    /// Last Updated: 2026-02-16
    /// What Was Changed: Inital Creation
    /// </summary>
    public class PaginatedResult<T>
    {
        public List<T> Item { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages { get; set; } 
    }
}
