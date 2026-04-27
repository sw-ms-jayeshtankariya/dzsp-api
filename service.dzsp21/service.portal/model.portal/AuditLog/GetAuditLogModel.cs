using component.common.model;

using System;
using System.Collections.Generic;

namespace model.portal
{
    public class GetAuditLogRequestModel : GridPaginationRequestModel
    {
        public GetAuditLogFilterRequestModel Filters { get; set; }
    }
    public class GetAuditLogFilterRequestModel
    {
        public string[] AppNames { get; set; }
        public string[] Modules { get; set; }
        public string[] Users { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }
    public class GetAuditLogResponseModel : GridPaginationResponseModel<ViewAuditLogModel>
    {
    }

    public class GetAuditLogFilterResponseModel
    {
        public List<FilterValueModel> AppName { get; set; }
        public List<FilterValueModel> Module { get; set; }
        public List<FilterValueModel> User { get; set; }
    }

}
