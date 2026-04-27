using System.Collections.Generic;

namespace model.mytraining
{
    public class ViewCourseModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Details { get; set; }
        public string ProviderId { get; set; }
        public string Provider { get; set; }
        public string FrequencyId { get; set; }
        public string Frequency { get; set; }
        public string FrequencyValue { get; set; }
        public string Attachment { get; set; }
        public string ClassificationId { get; set; }
        public string Classification { get; set; }
        public FileInfoModel AcknowledgementForm { get; set; }
        public string DepartmentId { get; set; }
        public string[] Providers { get; set; }
        public string[] AlternateCourses { get; set; }
        public string[] AnnexIds { get; set; }
        public string[] DepartmentIds { get; set; }
        public string[] JobPositions { get; set; }
        public string Status { get; set; }
        public List<KeyValuePair<string, int>> ScheduleStatusCount { get; set; }
    }
}
