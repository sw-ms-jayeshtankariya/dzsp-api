using System;
using System.Collections.Generic;

namespace db.mytraining.Entity
{
    public class Schedule
    {
        public string ScheduleId { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string CourseFullName { get { return (CourseCode + " - " + CourseName).ToUpper(); } }
        public string Notes { get; set; }
        public string Location { get; set; }
        public DateTime ScheduledDate { get; set; }
        public TimeOnly ScheduledTime { get; set; }
        public DateTime ScheduleDateTime { get { return ScheduledDate.Date.AddHours(ScheduledTime.Hour).AddMinutes(ScheduledTime.Minute); } }
        public int AvailableSeats { get; set; }
        public int Capacity { get; set; }
        public int AllocatedSeats { get { return Capacity - AvailableSeats; } }
        public string ProviderId { get; set; }
        public string ProviderCode { get; set; }
        public string ProviderName { get; set; }
        public string ProviderFullName { get { return (ProviderCode + " - " + ProviderName).ToUpper(); } }
        public string Trainer { get; set; }
        public string StatusId { get; set; }
        public string Status { get; set; }
        public List<Roster> Rosters { get; set; }
        public int RosterCount { get; set; }
        public List<KeyValuePair<string, int>> RosterStatusCount { get; set; }
        public string FileId { get; set; }
        public string CourseAttachment { get; set; }
        public string DisableGenerateCertificate { get; set; }
    }
}
