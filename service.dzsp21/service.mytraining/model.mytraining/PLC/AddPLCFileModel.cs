using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddPLCFileRequestModel
    {
        public string FileId { get; set; }
        [Required]
        public string FileName { get; set; }
        [Required]
        public string UniqueName { get; set; }
        public string FileTitle { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public string PLCId { get; set; }
        public string PLCName { get; set; }
        public string UploadedBy { get; set; }
    }

    public class DeletePLCFileRequestModel
    {
        public string FileId { get; set; }
        public string PLCId { get; set; }
        public string PLCName { get; set; }
    }

    public class PLCFileResponseModel
    {
        public bool Success { get; set; }
        public object FilePath { get; set; }
    }
}
