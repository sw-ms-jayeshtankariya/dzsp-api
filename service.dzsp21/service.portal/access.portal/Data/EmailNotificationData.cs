using access.portal.Interface;

using AutoMapper;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

using EmailNotifications_Column = component.common.model.Struct.EPortal.Database.EmailNotifications.Columns;
using EmailNotifications_CRUDColumn = component.common.model.Struct.EPortal.Database.EmailNotifications.CRUDColumns;
using EmailNotifications_Parameters = component.common.model.Struct.EPortal.Database.EmailNotifications.Parameters;
using EmailNotifications_SP = component.common.model.Struct.EPortal.Database.EmailNotifications.StoredProcedures;

namespace access.portal.Data
{
    /// <summary>
    /// EmailNotificationData
    /// </summary>
    public class EmailNotificationData : DatabaseHelper, IEmailNotificationData
    {
        private readonly IOracleRepository _oracleRepository;
        private readonly IMapper _mapper;
        public EmailNotificationData(IOracleRepository oracleRepository, IMapper mapper)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
            _mapper = mapper;
        }
        /// <summary>
        /// Add to EmailNotification table for sending Emails
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        public async Task<int> AddAsync(EmailNotification notification)
        {
            var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.SUBJECT, Value = notification.Subject },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.MESSAGE, Value = notification.Message },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.TO_EMAILID, Value = notification.ToEmailId },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.CC_EMAILID, Value = notification.CCEmailId },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.CREATEDDATE, Value = DateTime.Now },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.SENDDATETIME, Value = notification.SendDateTime },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.EMAILTEMPLATE_ID, Value = notification.EmailTemplateId },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.ERROR, Value = notification.Error },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.ISSENT, Value = notification.IsSent ? 1 : 0 }
            };
            return await _oracleRepository.Insert(EmailNotifications_SP.USP_ADD_NOTIFICATION, CommandType.StoredProcedure, parameters.ToArray(), 0);
        }
        /// <summary>
        /// Update Sent Status, Date and Error if any in EmailNotification table after sending Emails
        /// </summary>
        /// <param name="notification"></param>
        /// <returns></returns>
        public async Task<int> UpdateAsync(EmailNotification notification)
        {
            try
            {
                var parameters = new List<OracleParameter>
            {
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.ID, Value = notification.Id },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.ISSENT, Value = notification.IsSent ? 1 : 0 },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.ERROR, Value = notification.Error },
                new OracleParameter(){ ParameterName = EmailNotifications_CRUDColumn.SENDDATETIME, Value = DateTime.Now },
            };
                return await _oracleRepository.Update(EmailNotifications_SP.USP_UPDATE_NOTIFICATION, CommandType.StoredProcedure, parameters.ToArray());
            }
            catch (Exception e)
            {
                return -1;
            }
        }
        /// <summary>
        /// Bulk update of Email Notifications 
        /// </summary>
        /// <param name="notifications"></param>
        /// <returns></returns>
        public async Task<int> BulkUpdateAsync(List<EmailNotification> notifications)
        {
            try
            {
                var emails = new List<EmailNotification_Record_Obj>();
                foreach (EmailNotification notification in notifications)
                {
                    EmailNotification_Record_Obj email = new()
                    {
                        id = notification.Id,
                        senddatetime = notification.SendDateTime,
                        errorval = notification.Error,
                        issent = notification.IsSent ? 1 : 0
                    };
                    emails.Add(email);
                }
                var obj = new EmailNotification_Table_type
                {
                    Values = emails.ToArray()
                };

                var parameters = new List<OracleParameter>
                {
                    new OracleParameter() {
                        ParameterName = EmailNotifications_Parameters.EMAILNOTIFICATION_BULK_TYPE_PARAMETER
                        ,OracleDbType = OracleDbType.Array
                        ,UdtTypeName =  EmailNotifications_Parameters.EMAILNOTIFICATION_TABLE_TYPE
                        ,Value = obj
                        ,Direction = ParameterDirection.Input
                        }
                };

                return await _oracleRepository.BulkUpdate(EmailNotifications_SP.USP_BULK_UPDATE_NOTIFICATION, CommandType.StoredProcedure, parameters.ToArray());
            }
            catch (Exception e)
            {
                return -1;
            }
        }
        /// <summary>
        /// /// Bulk insert of Email Notifications 
        /// </summary>
        /// <param name="notifications"></param>
        /// <returns></returns>
        public async Task<int> BulkInsertAsync(List<EmailNotification> notifications)
        {
            try
            {
                var emails = new List<EmailNotification_Record_Obj>();
                foreach (EmailNotification notification in notifications)
                {
                    EmailNotification_Record_Obj email = new()
                    {
                        id = notification.Id,
                        senddatetime = notification.SendDateTime,
                        errorval = notification.Error,
                        issent = notification.IsSent ? 1 : 0,

                        ccemailid = notification.CCEmailId,
                        createddate = notification.CreatedDate,
                        emailtemplateid = notification.EmailTemplateId,
                        message = notification.Message,
                        subject = notification.Subject,
                        toemailid = notification.ToEmailId
                    };
                    emails.Add(email);
                }
                var obj = new EmailNotification_Table_type
                {
                    Values = emails.ToArray()
                };

                var parameters = new List<OracleParameter>
                {
                    new OracleParameter() {
                        ParameterName = EmailNotifications_Parameters.EMAILNOTIFICATION_BULK_TYPE_PARAMETER
                        ,OracleDbType = OracleDbType.Array
                        ,UdtTypeName =  EmailNotifications_Parameters.EMAILNOTIFICATION_TABLE_TYPE
                        ,Value = obj
                        ,Direction = ParameterDirection.Input
                        }
                };

                return await _oracleRepository.BulkUpdate(EmailNotifications_SP.USP_BULK_INSERT_NOTIFICATION, CommandType.StoredProcedure, parameters.ToArray());
            }
            catch (Exception e)
            {
                return -1;
            }
        }

        /// <summary>
        /// Get EmailNotification detail by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<EmailNotification> GetByIdAsync(int id)
        {
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = EmailNotifications_CRUDColumn.ID, Value = id } ,
                new OracleParameter() { ParameterName = EmailNotifications_Parameters.EMAILNOTIFICATION_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
            };

            DataTable dtNotification = await Task.FromResult(_oracleRepository.GetDataTable(EmailNotifications_SP.USP_GET_NOTIFICATION_BY_ID, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtNotification != null && dtNotification.Rows.Count == 1)
            {
                EmailNotification notification = GetNotificationsFromDataRow(dtNotification.Rows[0]);
                if (notification != null)
                    return notification;
            }
            return null;
        }
        /// <summary>
        /// Get all unsend Emails
        /// </summary>
        /// <returns></returns>
        public async Task<List<EmailNotificationModel>> GetAllPendingNotificationAsync()
        {
            try
            {
                var refparameters = new OracleParameter[1];
                refparameters[0] = new OracleParameter(EmailNotifications_Parameters.EMAILNOTIFICATION_REF_CURSOR, OracleDbType.RefCursor, ParameterDirection.Output);
                List<EmailNotification> notifications = new();
                DataTable dtNotifications = await Task.FromResult(_oracleRepository.GetDataTable(EmailNotifications_SP.USP_GET_NOTIFICATIONLIST, CommandType.StoredProcedure, refparameters));

                if (dtNotifications != null && dtNotifications.Rows.Count > 0)
                {
                    notifications = GetListFromDataTable(dtNotifications);
                }
                List<EmailNotificationModel> result = _mapper.Map<List<EmailNotificationModel>>(notifications);
                return result;
            }
            catch (Exception e)
            {
                return null;
            }
        }

        #region Helpers
        private List<EmailNotification> GetListFromDataTable(DataTable dtNotifications)
        {
            if (dtNotifications == null || dtNotifications.Rows.Count == 0)
                return null;

            return (from DataRow drNotification in dtNotifications.Rows.Cast<DataRow>() select GetNotificationsFromDataRow(drNotification)).ToList();
        }
        private EmailNotification GetNotificationsFromDataRow(DataRow drNotification)
        {
            if (drNotification == null)
                return null;

            return new EmailNotification()
            {
                Id = Convert.ToInt32(drNotification[EmailNotifications_Column.ID]),
                EmailTemplateId = Convert.ToInt32(drNotification[EmailNotifications_Column.EMAILTEMPLATE_ID]),
                Subject = Convert.ToString(drNotification[EmailNotifications_Column.SUBJECT]),
                Message = Convert.ToString(drNotification[EmailNotifications_Column.MESSAGE]),
                ToEmailId = Convert.ToString(drNotification[EmailNotifications_Column.TO_EMAILID]),
                CCEmailId = Convert.ToString(drNotification[EmailNotifications_Column.CC_EMAILID]),
                Error = Convert.ToString(drNotification[EmailNotifications_Column.ERROR]),
                CreatedDate = Convert.ToDateTime(drNotification[EmailNotifications_Column.CREATEDDATE]),
                SendDateTime = drNotification[EmailNotifications_Column.SENDDATETIME] != DBNull.Value ? Convert.ToDateTime(drNotification[EmailNotifications_Column.SENDDATETIME]) : null,
                IsSent = Convert.ToBoolean(drNotification[EmailNotifications_Column.ISSENT]),
            };
        }
        #endregion             
    }
}
