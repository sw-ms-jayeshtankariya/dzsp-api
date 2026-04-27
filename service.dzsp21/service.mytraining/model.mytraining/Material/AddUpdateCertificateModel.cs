using System.ComponentModel.DataAnnotations;

namespace model.mytraining
{
    public class AddCertificateRequestModel
    {
        public string FileId { get; set; }
        [Required]
        public string FileName { get; set; }
        [Required]
        public string UniqueName { get; set; }
        public string FilePath { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
    }
    public class AddCertificateResponseModel
    {
        public bool Success { get; set; }
        public string FilePath { get; set; }
    }
}
