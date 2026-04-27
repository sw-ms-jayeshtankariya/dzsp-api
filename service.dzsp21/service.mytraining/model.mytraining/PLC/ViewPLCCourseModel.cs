namespace model.mytraining
{
    public class ViewPLCCourseModel
    {
        public string Id { get; set; }
        public string PLCId { get; set; }
        public string CourseId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string CourseFullName { get { return $"{CourseCode} - {CourseName}"; } }
        public string Classification { get; set; }
        public string Frequency { get; set; }
    }
}
