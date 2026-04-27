using component.common.model;

using System.Collections.Generic;

namespace model.mytraining
{
    public class GetCourseRequestModel : GridPaginationRequestModel
    {
        public string ProviderId { get; set; }
        public GetCourseFilterRequestModel Filters { get; set; }
    }
    public class GetCourseFilterRequestModel
    {
        public string[] Providers { get; set; }
        public string[] Frequencies { get; set; }
        public string[] Classifications { get; set; }
        public string[] Types { get; set; }
        public string[] Status { get; set; }
        public string IsGetAllBasicCourseDetails { get; set; }
    }
    public class GetCourseResponseModel : GridPaginationResponseModel<ViewCourseModel>
    {

    }

    public class GetCourseFilterResponseModel
    {
        public List<FilterValueModel> Providers { get; set; }
        public List<FilterValueModel> Frequencies { get; set; }
        public List<FilterValueModel> Classifications { get; set; }
        public List<FilterValueModel> Status { get; set; }
    }
}
