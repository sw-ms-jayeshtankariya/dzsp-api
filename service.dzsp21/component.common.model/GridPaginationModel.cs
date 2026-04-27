using System.Collections.Generic;

namespace component.common.model
{
    public class GridPaginationRequestModel
    {
        public string SearchKey { get; set; } = string.Empty;
        public string SortColumn { get; set; } = string.Empty;
        public string SortDirection { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public bool Export { get; set; } = false;
    }

    public class GridPaginationResponseModel<T>
    {
        public List<T> Data { get; set; }
        public bool HasData { get { return Data != null && Data.Count > 0; } }
        public int TotalRecords { get; set; } = 0;
    }
}
