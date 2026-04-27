using System.Collections.Generic;

namespace model.mytraining
{
    public class AddPLCCourseRequestModel
    {
        public string PLCId { get; set; }
        public string PLCName { get; set; }
        public List<PLCCourse> Courses { get; set; }
    }
    public class PLCCourse
    {
        public string CourseId { get; set; }
        public string CourseName { get; set; }
    }
    public class PLCCourseResponseModel
    {
        public bool Success { get; set; }
    }
}
