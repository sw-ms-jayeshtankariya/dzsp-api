
using component.common.model.EPortal.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.mytraining.Interface
{
    public interface IEmailNotificationData
    {
        Task<EmailTemplateModel> GetEmailTemplateByName(string templateName);
        Task<int> BulkInsertAsync(List<EmailNotification> notifications);
    }
}
