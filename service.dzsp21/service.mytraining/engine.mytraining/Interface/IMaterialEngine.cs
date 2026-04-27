using model.mytraining;

using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IMaterialEngine
    {
        Task<AddMaterialResponseModel> AddAsync(AddMaterialRequestModel model, bool createLog);
        Task<GetMaterialResponseModel> GetAllAsync(GetMaterialRequestModel model);
        Task<GetVerifyFilesResponseModel> GetVerifiedFiles(GetVerifyFilesRequestModel model);
        Task<ViewMaterialModel> GetAsync(string materialId);
        Task<bool> DeleteAsync(string fileId, string courseName, bool createLog);
        Task<bool> UploadFile(UploadFileInfoModel model);
        Task<DownloadFileResponseModel> DownloadFile(FileInfoModel model);
        Task<ValidFileInfo> ValidFiles();
    }
}
