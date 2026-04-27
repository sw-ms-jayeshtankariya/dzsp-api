using System;

namespace model.mytraining
{
    public class AddUpdateCourseEmployeeRequestModel
    {
        public string RosterId { get; set; }
        public string CourseEmployeeId { get; set; }
        public string CourseId { get; set; }
        public string EmployeeId { get; set; }
        public string ScheduleId { get; set; }

        public DateTime? ScheduleDate { get; set; }
        public string Location { get; set; }
        public string Classification { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeEmail { get; set; }
        public AddCertificateRequestModel Certificate { get; set; }
        public string SendNotifyEmail { get; set; }

        public string CourseAttachment { get; set; }
        public string CourseFullName { get; set; }
        public string Trainer { get; set; }
        public string ProviderId { get; set; }
        public string ProviderFullName { get; set; }
    }

    public class AddUpdateCourseEmployeeResponseModel
    {
        public bool Success { get; set; }
        public object FilePath { get; set; }
    }

    public class GenerateCertificateRequestModel
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string ScheduleId { get; set; }
    }
    public class GenerateCertificateResponseModel
    {
        public bool Success { get; set; }
    }
}
