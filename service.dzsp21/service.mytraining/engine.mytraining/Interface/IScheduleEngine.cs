using model.mytraining;
using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IScheduleEngine
    {
        Task<AddUpdateScheduleResponseModel> AddAsync(AddUpdateScheduleRequestModel model);
        Task<AddUpdateScheduleResponseModel> UpdateAsync(AddUpdateScheduleRequestModel model);
        Task<ViewScheduleModel> GetAsync(string scheduleId);
        Task<GetScheduleResponseModel> GetAllAsync(GetScheduleRequestModel model);
        Task<GetScheduleFilterResponseModel> GetFilterAsync();
        Task<bool> DeleteAsync(string scheduleId);
        Task<DownloadFileResponseModel> DownloadFile(FileInfoModel model);
    }
}
