using System;
using System.Collections.Generic;

namespace model.mytraining
{
    public class ViewScheduleModel
    {
        public string ScheduleId { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string Notes { get; set; }
        public string Location { get; set; }
        public DateTime ScheduledDate { get; set; }
        public TimeOnly ScheduledTime { get; set; }
        public int AvailableSeats { get; set; }
        public int Capacity { get; set; }
        public int AllocatedSeats { get; set; }
        public string ProviderId { get; set; }
        public string ProviderCode { get; set; }
        public string ProviderName { get; set; }
        public string ProviderFullName { get; set; }
        public string Trainer { get; set; }
        public string StatusId { get; set; }
        public string Status { get; set; }
        public int RosterCount { get; set; }
        public List<KeyValuePair<string, int>> RosterStatusCount { get; set; }
        public FileInfoModel RosterCopy { get; set; }
        public string CourseAttachment { get; set; }
        public string DisableGenerateCertificate { get; set; }
    }
}
