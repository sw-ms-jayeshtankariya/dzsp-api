using System;
using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddUpdateScheduleRequestModel
    {
        public string ScheduleId { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        [Required]
        public DateTime ScheduledDate { get; set; }
        [Required]
        public TimeOnly ScheduledTime { get; set; }
        public string Location { get; set; }
        public string Trainer { get; set; }
        public int Capacity { get; set; }
        public string ProviderId { get; set; }
        public string Notes { get; set; }
        public string StatusId { get; set; }
        public string Status { get; set; }
        public bool IsCancelStatus { get; set; }
        public bool IsCompleteStatus { get; set; }
        public RosterCopyRequestModel RosterCopy { get; set; }
        public bool? InlineEdit { get; set; }
    }

    public class AddUpdateScheduleResponseModel
    {
        public bool Success { get; set; }
    }

    public class RosterCopyRequestModel
    {
        [Required]
        public string FileName { get; set; }
        [Required]
        public string UniqueName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
    }
    public class RosterCopyResponseModel
    {
        public bool Success { get; set; }
        public FileInfoModel RosterCopy { get; set; }
    }
}
