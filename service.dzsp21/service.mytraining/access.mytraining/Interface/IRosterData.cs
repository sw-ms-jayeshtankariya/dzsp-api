using component.common.model.EPortal.Entity;
using db.mytraining.Entity;

using model.mytraining;

using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IRosterData
    {
        Task<GetRosterFilterResponseModel> GetFilterAsync(string scheduleId);
        Task<GetRosterResponseModel> GetAllAsync(GetRosterRequestModel model);
        Task<int> AddAsync(string scheduleId, string employeeId, string employeeName, string employeeEmail, string employeePhone, string statusId, string createdBy);
        Task<Roster> GetByIdAsync(string rosterId);
        Task<Roster> GetByEmailAsync(string scheduleId, string email);
        Task<int> UpdateStatusAsync(string rosterId, string statusId);
        Task<bool> DeleteAsync(string rosterId, string scheduleId);
        Task<int> GetCount(string scheduleId);
        Task<GetRosterEmployeeResponseModel> GetAllEmployeeAsync(GetRosterEmployeeRequestModel model);
        Task<int> UpdateEmailNotifyAsync(string rosterIds, string status);
        EmailNotification CreateEmailNotification(EmailTemplateModel emailTemplate, string employeeName, string primaryEmail, string secondaryEmail, string courseName, string scheduleDate, string scheduleTime, string location, string trainer);
    }
}
