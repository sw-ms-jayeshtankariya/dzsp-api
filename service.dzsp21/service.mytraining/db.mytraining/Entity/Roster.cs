using System;
using System.IO;

namespace db.mytraining.Entity
{
    public class Roster
    {
        public string RosterId { get; set; }
        public string ScheduleId { get; set; }
        public string EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string PrimaryEmail { get; set; }
        public string SecondaryEmail { get; set; }
        public string PhoneNumber { get; set; }
        public string PLCId { get; set; }
        public string PLCCode { get; set; }
        public string PLCName { get; set; }
        public string AnnexId { get; set; }
        public string AnnexNo { get; set; }
        public string AnnexName { get; set; }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string StatusId { get; set; }
        public string Status { get; set; }
        public DateTime RosterDate { get; set; }
        public string CourseEmployeeId { get; set; }
        public string CourseId { get; set; }
        public string Attachment { get; set; }
        public string Location { get; set; }
        public string Classification { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string UniqueName { get { return FilePath != null ? Path.GetFileName(FilePath) : string.Empty; } }
        public string NotifyEmail { get; set; }
    }
}
