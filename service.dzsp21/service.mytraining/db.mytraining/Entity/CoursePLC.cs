namespace db.mytraining.Entity
{
    public class CoursePLC
    {
        public string Id { get; set; }
        public string PLCId { get; set; }
        public string PLCCode { get; set; }
        public string PLCName { get; set; }
        public string PLCFullName { get { return $"{PLCCode} - {PLCName}"; } }
        public string CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string CourseFullName { get { return $"{CourseCode} - {CourseName}"; } }
        public string DepartmentId { get; set; }
        public string AnnexId { get; set; }
        public string ClassificationId { get; set; }
        public string Classification { get; set; }
        public string FrequencyId { get; set; }
        public string Frequency { get; set; }
    }
}
