using access.portal.Interface;

using AutoMapper;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.communication;
using component.exception;
using component.helper;

using engine.portal.Interface;

using model.portal;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace engine.portal
{
    public class EmailNotificationEngine : ValidationHelper, IEmailNotificationEngine
    {
        #region Properties
        private readonly IMapper _mapper;
        private readonly IEmailNotificationData _notificationData;
        private readonly IEmailService _emailService;
        #endregion

        public EmailNotificationEngine(IMapper mapper, IEmailNotificationData notificationData, IEmailService emailService)
        {
            _mapper = mapper;
            _notificationData = notificationData;
            _emailService = emailService;
        }
        /// <summary>
        /// Add Email Notification
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<int> AddAsync(AddEmailNotificationModel model)
        {
            if (model == null || string.IsNullOrEmpty(model.ToEmailId))
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            EmailNotification notification = _mapper.Map<EmailNotification>(model);
            return await _notificationData.AddAsync(notification);
        }
        /// <summary>
        /// Update EmailNotification status
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        /// <exception cref="NotFoundCustomException"></exception>
        public async Task<int> UpdateAsync(UpdateEmailNotificationModel model)
        {
            if (model == null || model.Id <= 0)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _ = await _notificationData.GetByIdAsync(model.Id) ?? throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, "NotificationId");
            EmailNotification notification = _mapper.Map<EmailNotification>(model);
            return await _notificationData.UpdateAsync(notification);
        }
        /// <summary>
        /// Get By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<ViewEmailNotificationModel> GetAsync(int id)
        {
            var notification = await _notificationData.GetByIdAsync(id);
            if (notification == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, "NotificationId");

            return _mapper.Map<ViewEmailNotificationModel>(notification);
        }
        /// <summary>
        /// Get All Pending Email Notifications
        /// </summary>
        /// <returns></returns>
        public async Task<List<EmailNotificationModel>> GetAllPendingNotificationAsync()
        {
            return await _notificationData.GetAllPendingNotificationAsync();
        }
        /// <summary>
        /// Send All Pending Emails
        /// </summary>
        /// <returns></returns>
        public async Task<bool> SendPendingEmailNotifications()
        {
            List<EmailNotificationModel> notificationList = await _notificationData.GetAllPendingNotificationAsync();
            List<EmailNotification> emailResponses = new();

            if (notificationList.Any())
            {
                foreach (EmailNotificationModel notification in notificationList)
                {
                    EmailResponseModel emailResponse = new();
                    EmailNotification emailNotification = new();

                    List<UserEmail> toEmails = new();
                    List<UserEmail> ccEmails = new();
                    if (!string.IsNullOrEmpty(notification.ToEmailId))
                    {
                        List<string> emails = new();
                        emails = notification.ToEmailId.TrimEnd(';').Split(";").ToList();
                        foreach (var e in emails)
                        {
                            UserEmail userEmail = new() { Email = e };
                            toEmails.Add(userEmail);
                        }
                    }
                    else
                    {
                        emailNotification.Id = notification.Id;
                        emailNotification.IsSent = false;
                        emailNotification.Error = "To EmailId is not Specified.";
                        emailNotification.SendDateTime = DateTime.Now;
                        emailResponses.Add(emailNotification);
                        continue;
                    }
                    if (!string.IsNullOrEmpty(notification.CCEmailId))
                    {
                        List<string> emails = new();
                        emails = notification.CCEmailId.TrimEnd(';').Split(";").ToList();
                        foreach (var e in emails)
                        {
                            UserEmail userEmail = new() { Email = e };
                            ccEmails.Add(userEmail);
                        }
                    }

                    EmailNotificationRequestModel email = new()
                    {
                        Id = notification.Id,
                        Subject = notification.Subject,
                        Message = notification.Message,
                        ToEmails = toEmails,
                        CcEmails = ccEmails,
                    };

                    emailResponse = await _emailService.SendEmailNotifications(email);
                    //For Bulk Update
                    emailNotification = new()
                    {
                        Id = notification.Id,
                        IsSent = emailResponse.Status,
                        Error = emailResponse.Error,
                        SendDateTime = DateTime.Now
                    };
                    emailResponses.Add(emailNotification);

                    //Individual Update in Notification Table
                    //await _notificationData.UpdateAsync(emailNotification);
                }
            }
            //Bulk Update in Notification Table
            await _notificationData.BulkUpdateAsync(emailResponses);
            return true;
        }
    }
}
