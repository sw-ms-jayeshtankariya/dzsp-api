using component.common.model.EPortal.Entity;

using model.portal;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    /// <summary>
    /// Interface EmailNotification Data Layer
    /// </summary>
    public interface IEmailNotificationData
    {
        /// <summary>
        /// Get EmailNotification detail by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<EmailNotification> GetByIdAsync(int id);
        /// <summary>
        /// Get all unsend Emails
        /// </summary>
        /// <returns></returns>
        Task<List<EmailNotificationModel>> GetAllPendingNotificationAsync();
        /// <summary>
        /// Add to EmailNotification table for sending Emails
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        Task<int> AddAsync(EmailNotification notification);
        /// <summary>
        /// Update Sent Status, Date and Error if any in EmailNotification table after sending Emails
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        Task<int> UpdateAsync(EmailNotification notification);
        Task<int> BulkUpdateAsync(List<EmailNotification> notifications);
        Task<int> BulkInsertAsync(List<EmailNotification> notifications);
    }
}
