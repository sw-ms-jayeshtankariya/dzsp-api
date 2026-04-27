using model.mytraining;
using System.Threading.Tasks;

namespace engine.mytraining.Interface
{
    public interface IRosterEngine
    {
        Task<RosterResponseModel> AddAsync(AddUpdateRosterRequestModel model);
        Task<RosterResponseModel> UpdateStatusAsync(AddUpdateRosterRequestModel model);
        Task<ViewRosterModel> GetAsync(string rosterId);
        Task<GetRosterResponseModel> GetAllAsync(GetRosterRequestModel model);
        Task<GetRosterFilterResponseModel> GetFilterAsync(string scheduleId);
        Task<bool> DeleteAsync(DeleteRosterRequestModel model);
        Task<int> GetCountAsync(string scheduleId);
        Task<GetRosterEmployeeResponseModel> GetAllEmployeeAsync(GetRosterEmployeeRequestModel model);
        Task<bool> ExportAsync(GetRosterRequestModel model);
        Task<bool> DeleteCertificateAsync(RosterCertificateRequestModel model);
        Task<DownloadFileResponseModel> DownloadFile(RosterCertificateRequestModel model);
    }
}
