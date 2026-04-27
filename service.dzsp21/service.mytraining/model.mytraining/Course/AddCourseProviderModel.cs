using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddCourseProviderRequestModel
    {
        [Required]
        public string CourseId { get; set; }
        [Required]
        public string ProviderId { get; set; }
        public bool IsPrimary { get; set; }
    }
    public class AddCourseProviderResponseModel
    {
        public bool Success { get; set; }
    }
}
