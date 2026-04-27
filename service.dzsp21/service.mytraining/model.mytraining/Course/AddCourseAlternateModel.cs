using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddCourseAlternateRequestModel
    {
        [Required]
        public string CourseId { get; set; }
        [Required]
        public string AlternateId { get; set; }
    }
    public class AddCourseAlternateResponseModel
    {
        public bool Success { get; set; }
    }
}
