using System;
using System.IO;

namespace db.mytraining.Entity
{
    public class JobDescription
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string UniqueName { get { return !string.IsNullOrEmpty(FilePath) ? Path.GetFileName(FilePath) : string.Empty; } }
        public long FileSize { get; set; }
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public string FileTitle { get; set; }
        public string Description { get; set; }
        public DateTime UploadedDate { get; set; }
        public string UploadedBy { get; set; }
    }
}
