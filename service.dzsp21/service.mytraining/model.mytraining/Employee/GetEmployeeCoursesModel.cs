using component.common.model;

using System;
using System.Collections.Generic;

namespace model.mytraining
{
    public class GetEmployeeCourseRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; }
        public GetEmployeeCourseFilterRequestModel Filters { get; set; }
    }
    public class GetEmployeeCourseFilterRequestModel
    {
        public string[] CourseCodes { get; set; }
        public string[] CourseNames { get; set; }
        public string[] CourseClassifications { get; set; }
        public string[] Providers { get; set; }
        public string[] Annexes { get; set; }
        public string[] Departments { get; set; }
        public string[] PLCs { get; set; }
        public string[] Frequencies { get; set; }
        public DateTime? CompletionStartDate { get; set; }
        public DateTime? CompletionEndDate { get; set; }
        public DateTime? ExpirationStartDate { get; set; }
        public DateTime? ExpirationEndDate { get; set; }
        public string[] RequiredTrainings { get; set; }
    }
    public class GetEmployeeCourseResponseModel : GridPaginationResponseModel<ViewEmployeeCourseModel>
    {
    }
    public class GetEmployeeCourseFilterResponseModel
    {
        public List<FilterValueModel> CourseCodes { get; set; }
        public List<FilterValueModel> CourseNames { get; set; }
        public List<FilterValueModel> CourseClassifications { get; set; }
        public List<FilterValueModel> Providers { get; set; }
        public List<FilterValueModel> Annexes { get; set; }
        public List<FilterValueModel> Departments { get; set; }
        public List<FilterValueModel> PLCs { get; set; }
        public List<FilterValueModel> Frequencies { get; set; }
        public List<FilterValueModel> RequiredTrainings { get; set; }
    }
}
