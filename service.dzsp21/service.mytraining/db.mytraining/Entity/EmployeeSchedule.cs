namespace db.mytraining.Entity
{
    public class EmployeeSchedule
    {
        public string EmployeeId { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string Location { get; set; }

        public string RosterId { get; set; }
        public string CourseId { get; set; }
        public string CourseDescription { get; set; }

        public string ClassificationId { get; set; }
        public string Classification { get; set; }
        public string Requirement { get; set; }
        public string ScheduleDate { get; set; }
    }
}
