using model.portal;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IEmailNotificationEngine
    {
        /// <summary>
        /// Add EmailNotification
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<int> AddAsync(AddEmailNotificationModel model);
        /// <summary>
        /// Update Email Notification
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        Task<int> UpdateAsync(UpdateEmailNotificationModel model);
        /// <summary>
        /// Get EmailNotitifcation by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<ViewEmailNotificationModel> GetAsync(int id);
        /// <summary>
        /// Get All Pending EmailNotififcation
        /// </summary>
        /// <returns></returns>
        Task<List<EmailNotificationModel>> GetAllPendingNotificationAsync();
        /// <summary>
        /// Send Email Notifications
        /// </summary>
        /// <returns></returns>
        Task<bool> SendPendingEmailNotifications();
    }
}
