using component.common.model;
using System.Collections.Generic;

namespace model.mytraining
{
    public class GetRosterRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
        public GetRosterFilterRequestModel Filters { get; set; }
    }
    public class GetRosterFilterRequestModel
    {
        public string[] Annex { get; set; }
        public string[] Department { get; set; }
        public string[] PLC { get; set; }
    }
    public class GetRosterResponseModel : GridPaginationResponseModel<ViewRosterModel>
    {
    }

    public class GetRosterFilterResponseModel
    {
        public List<FilterValueModel> Annex { get; set; }
        public List<FilterValueModel> Department { get; set; }
        public List<FilterValueModel> PLC { get; set; }
        public List<FilterValueModel> Status { get; set; }
    }
}
