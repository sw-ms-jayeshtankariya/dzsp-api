using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddMaterialRequestModel
    {
        public string FileId { get; set; }
        [Required]
        public string FileName { get; set; }
        [Required]
        public string UniqueName { get; set; }
        public string CourseId { get; set; }
        public string CourseName { get; set; }
        public string Description { get; set; }
        public string FileUrl { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public bool IsFile { get; set; }
        public string PLCOnly { get; set; }
    }
    public class AddMaterialResponseModel
    {
        public bool Success { get; set; }
        public string MaterialId { get; set; }
    }
}
