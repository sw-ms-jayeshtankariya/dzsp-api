using System;
using System.Text.Json.Serialization;

namespace model.mytraining
{
    public class ViewEmployeeCourseModel
    {
        public string Id { get; set; }
        public string CourseId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string ProviderId { get; set; }
        public string Provider { get; set; }
        [JsonIgnore]
        public string FrequencyId { get; set; }
        public string Frequency { get; set; }
        public string FrequencyValue { get; set; }
        public string Location { get; set; }
        public string ClassificationId { get; set; }
        public string Classification { get; set; }
        public string AnnexId { get; set; }
        public string AnnexNo { get; set; }
        [JsonIgnore]
        public string AnnexName { get; set; }
        [JsonIgnore]
        public string AnnexFullName { get { return !string.IsNullOrEmpty(AnnexName) ? $"{AnnexNo} - {AnnexName}" : string.Empty; } }
        public string DepartmentId { get; set; }
        public string DepartmentName { get; set; }
        public string DepartmentFullName { get { return !string.IsNullOrEmpty(DepartmentName) ? $"{AnnexNo} - {DepartmentName}" : string.Empty; } }
        [JsonIgnore]
        public string PLCId { get; set; }
        public string PLCCode { get; set; }
        [JsonIgnore]
        public string PLCName { get; set; }
        [JsonIgnore]
        public string PLCFullName { get { return $"{PLCCode} - {PLCName}"; } }
        public string RequiredTraining { get; set; }

        public DateTime? CompletionDate { get; set; }
        public DateTime? ExpirationDate { get; set; }
        public string Attachment { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string UniqueName { get; set; }
    }
}
