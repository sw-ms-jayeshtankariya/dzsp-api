using model.mytraining;

using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IPLCEngine
    {
        Task<GetPLCCourseFilterResponseModel> GetCourseFilterAsync(string plcId);
        Task<GetPLCCourseResponseModel> GetAllPLCCourseAsync(GetPLCCourseRequestModel model);
        Task<GetPLCCourseResponseModel> GetAllCourseAsync(GetPLCCourseRequestModel model);
        Task<PLCCourseResponseModel> AddPLCCourseAsync(AddPLCCourseRequestModel model);
        Task<bool> DeletePLCCourseAsync(string plcCourseId);
        Task<GetPLCFileResponseModel> GetAllPLCFileAsync(GetPLCFileRequestModel model);
        Task<PLCFileResponseModel> AddPLCFileAsync(AddPLCFileRequestModel model);
        Task<bool> DeletePLCFileAsync(DeletePLCFileRequestModel model);
        Task<DownloadFileResponseModel> DownloadPLCFile(string plcId, FileInfoModel model);
        Task<ValidFileInfo> ValidFiles();
        Task<GetVerifyFilesResponseModel> GetVerifiedFiles(GetVerifyFilesRequestModel model);
        Task<bool> UploadFile(UploadFileInfoModel model);
    }
}
