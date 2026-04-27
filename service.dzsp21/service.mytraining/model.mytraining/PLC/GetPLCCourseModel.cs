using component.common.model;
using System.Collections.Generic;

namespace model.mytraining
{
    public class GetPLCCourseRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
        public GetPLCCourseFilterRequestModel Filters { get; set; }
    }
    public class GetPLCCourseFilterRequestModel
    {
        public string[] CourseCodes { get; set; }
        public string[] CourseNames { get; set; }
        public string[] ClassificationIds { get; set; }
        public string[] FrequencyIds { get; set; }
    }
    public class GetPLCCourseResponseModel : GridPaginationResponseModel<ViewPLCCourseModel>
    {

    }

    public class GetPLCCourseFilterResponseModel
    {
        public List<FilterValueModel> CourseCodes { get; set; }
        public List<FilterValueModel> CourseNames { get; set; }
        public List<FilterValueModel> Classifications { get; set; }
        public List<FilterValueModel> Frequencies { get; set; }
    }
}
