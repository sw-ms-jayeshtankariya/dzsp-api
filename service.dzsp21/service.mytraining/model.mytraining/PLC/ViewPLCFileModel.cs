using System;

namespace model.mytraining
{
    public class ViewPLCFileModel
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string UniqueName { get; set; }
        public long FileSize { get; set; }
        public string FileType { get; set; }
        public string FileTitle { get; set; }
        public string Description { get; set; }
        public DateTime UploadedDate { get; set; }
        public string UploadedBy { get; set; }
    }
}
