using Microsoft.AspNetCore.Http;

using System.Collections.Generic;

namespace model.mytraining
{
    public class VerifyFileInfoModel
    {
        public string FileName { get; set; }
        public long FileByteSize { get; set; }
        public string UniqueFileName { get; set; }
        public long ChunkByteSize { get; set; }
        public long NoOfChunkSize { get; set; }
        public bool Success { get; set; }
        public string Error { get; set; }
    }
    public class GetVerifyFilesRequestModel
    {
        public List<VerifyFileInfoModel> Files { get; set; }
    }
    public class GetVerifyFilesResponseModel
    {
        public List<VerifyFileInfoModel> Files { get; set; }
    }

    public class UploadFileInfoModel
    {
        public string UniqueName { get; set; }
        public IFormFile FormFile { get; set; }
        public bool IsChunkFile { get; set; }
    }
    public class FileInfoModel
    {
        public string FileId { get; set; }
        public string FileName { get; set; }
        public string UniqueName { get; set; }
        public string FileType { get; set; }
        public string ReferenceName { get; set; }
    }
    public class DownloadFileResponseModel
    {
        public bool Success { get; set; }
        public byte[] FileBytes { get; set; }
        public string DownloadUrl { get; set; }
        public FileInfoModel FileInfo { get; set; }
    }
}
