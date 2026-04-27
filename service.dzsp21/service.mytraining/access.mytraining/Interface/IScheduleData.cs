using component.common.model.EPortal.Entity;
using db.mytraining.Entity;

using model.mytraining;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IScheduleData
    {
        Task<GetScheduleFilterResponseModel> GetFilterAsync();
        Task<GetScheduleResponseModel> GetAllScheduleAsync(GetScheduleRequestModel model);
        Task<int> AddAsync(AddUpdateScheduleRequestModel model, string createdBy);
        Task<Schedule> GetByIdAsync(string scheduleId);
        Task<int> UpdateAsync(AddUpdateScheduleRequestModel model, string lastModifiedBy);
        Task<bool> DeleteAsync(string scheduleId);
        Task<object> AddUpdateRosterCopyAsync(string scheduleId, RosterCopyRequestModel model);
        Task<Files> GetRosterCopyAsync(string scheduleId);
        Task<bool> DeleteRosterCopyAsync(string fileId);
        EmailNotification CreateEmailNotification(EmailTemplateModel emailTemplate, string employeeName, string primaryEmail, string secondaryEmail, string courseName,
            string scheduleDate, string scheduleTime, string location, string trainer, string expiryDate = "", string providerFullName = "", string rosterListUrl = "");
    }
}
