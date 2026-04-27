using System;

namespace model.mytraining
{
    public class ViewMaterialModel
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }
        public string Description { get; set; }
        public string ObjId { get; set; }
        public string FilePath { get; set; }
        public string FileUrl { get; set; }
        public string CreatedBy { get; set; }
        public DateTime Created { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime Modified { get; set; }
        public string PLCOnly { get; set; }
    }
}
