using System;

namespace db.mytraining.Entity
{
    public class CourseEmployee
    {
        public string EmployeeCourseId { get; set; }
        public string EmployeeId { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string Location { get; set; }
        public DateTime? ScheduleDate { get; set; }
        public DateTime? CompleteDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string PLCCode { get; set; }
        public string AnnexNo { get; set; }
        public string FileId { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string Class { get; set; }
        public string ProviderId { get; set; }
        public string Frequency { get; set; }
    }
}
