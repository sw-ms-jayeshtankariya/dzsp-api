using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddCoursePLCRequestModel
    {
        [Required]
        public string PLCId { get; set; }
        [Required]
        public string CourseId { get; set; }
    }
    public class AddCoursePLCResponseModel
    {
        public bool Success { get; set; }
    }
}
