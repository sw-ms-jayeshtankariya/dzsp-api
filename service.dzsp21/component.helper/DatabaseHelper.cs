using component.common.model;
using component.common.model.Struct;

using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace component.helper
{
    public class DatabaseHelper
    {
        public const string ACTIVE = "ACTIVE";
        public const string ARCHIVED = "ARCHIVED";
        public DatabaseHelper()
        {

        }
        public List<OracleParameter> GetPaginationParameters(GridPaginationRequestModel model, bool includeSearch = true, bool includePaging = true, bool includeSorting = true)
        {
            var parameters = new List<OracleParameter>();
            if (includeSearch)
                parameters.Add(new OracleParameter() { ParameterName = DatabaseCommonParam.SEARCH_KEY, Value = model.SearchKey });
            if (includePaging)
            {
                parameters.Add(new OracleParameter() { ParameterName = DatabaseCommonParam.PAGE_INDEX, Value = model.PageIndex });
                parameters.Add(new OracleParameter() { ParameterName = DatabaseCommonParam.PAGE_SIZE, Value = model.PageSize });
            }
            if (includeSorting)
            {
                parameters.Add(new OracleParameter() { ParameterName = DatabaseCommonParam.SORT_COLUMN, Value = model.SortColumn });
                parameters.Add(new OracleParameter() { ParameterName = DatabaseCommonParam.SORT_DIRECTION, Value = model.SortDirection });
            }

            return parameters;
        }
        public IQueryable<T> GetPaginationResult<T>(IQueryable<T> data, int pageIndex = -1, int pageSize = 0)
        {
            if (pageIndex > -1 && pageSize > 0)
            {
                data = data.Skip(pageIndex * pageSize).Take(pageSize);
            }
            return data;
        }
        public string GetCommaSeparatedValues(string[] data)
        {
            if (data == null)
                return string.Empty;
            return string.Join(",", data);
        }
        public int GetPageIndex(int value)
        {
            if (value < 0)
                value = 0;
            return value;
        }
        public int GetPageSize(int value)
        {
            if (value < 0)
                value = 0;
            return value;
        }
        public string GetSortColumn(string value, string defaultValue)
        {
            if (defaultValue == null)
                defaultValue = string.Empty;

            if (value == null)
                value = defaultValue;
            return value.ToLower();
        }
        public string GetSortDirection(string value, string defaultValue)
        {
            if (defaultValue == null)
                defaultValue = string.Empty;

            if (value == null)
                value = defaultValue;
            return value.ToLower();
        }
        public List<FilterValueModel> GetFilterListFromDataTable(DataTable dtFilters)
        {
            var result = new List<FilterValueModel>();
            if (dtFilters != null && dtFilters.Rows.Count > 0 &&
               dtFilters.Columns.Contains(FilterCommonParam.ID) && dtFilters.Columns.Contains(FilterCommonParam.VALUE) && dtFilters.Columns.Contains(FilterCommonParam.TYPE))
            {
                return (from DataRow drFilter in dtFilters.Rows.Cast<DataRow>() select GetFilterFromDataRow(drFilter)).ToList();
            }
            return result;
        }
        private FilterValueModel GetFilterFromDataRow(DataRow drFilter)
        {
            if (drFilter == null)
                return null;

            return new FilterValueModel()
            {
                Id = Convert.ToString(drFilter[FilterCommonParam.ID]),
                Value = Convert.ToString(drFilter[FilterCommonParam.VALUE]).Trim(),
                ParentId = drFilter.Table.Columns.Contains(FilterCommonParam.PARENT_ID) ? Convert.ToString(drFilter[FilterCommonParam.PARENT_ID]) : string.Empty,
                Value2 = drFilter.Table.Columns.Contains(FilterCommonParam.VALUE_2) ? Convert.ToString(drFilter[FilterCommonParam.VALUE_2]).Trim() : string.Empty,
                Type = Convert.ToString(drFilter[FilterCommonParam.TYPE]),
            };
        }
    }
}
