using component.common.model;
using System;
using System.Collections.Generic;

namespace model.mytraining
{
    public class GetScheduleRequestModel : GridPaginationRequestModel
    {
        public string ParentId { get; set; } //CourseId
        public GetScheduleFilterRequestModel Filters { get; set; }
    }
    public class GetScheduleFilterRequestModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string[] Courses { get; set; }
        public string MinCapacity { get; set; }
        public string MaxCapacity { get; set; }
        public string MinAvailableSeats { get; set; }
        public string MaxAvailableSeats { get; set; }
        public string[] Providers { get; set; }
        public string[] Status { get; set; }

        // Column Filters
        public string[] CourseCode { get; set; }
        public string[] CourseName { get; set; }
        public string Notes { get; set; }
        public string Location { get; set; }
        public string[] ScheduledDate { get; set; }
        public int? Capacity { get; set; }
        public int? AvailableSeats { get; set; }
        public string[] Trainer { get; set; }
        public string[] StatusId { get; set; }
        public string[] ProviderId { get; set; }
    }
    public class GetScheduleResponseModel : GridPaginationResponseModel<ViewScheduleModel>
    {
    }

    public class GetScheduleFilterResponseModel
    {
        public List<FilterValueModel> Providers { get; set; }
        public List<FilterValueModel> Courses { get; set; }
        public List<FilterValueModel> Status { get; set; }
        public List<FilterValueModel> CourseCodes { get; set; }
        public List<FilterValueModel> CourseNames { get; set; }
        public List<FilterValueModel> ScheduleDates { get; set; }
        public List<FilterValueModel> ScheduleTimes { get; set; }
        public List<FilterValueModel> Trainers { get; set; }
        public List<FilterValueModel> ProviderFullName { get; set; }
    }
}
