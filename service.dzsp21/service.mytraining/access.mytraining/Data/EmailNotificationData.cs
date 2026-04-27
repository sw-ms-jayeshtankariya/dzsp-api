using access.mytraining.Interface;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.helper;
using component.repository;
using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using EmailNotifications_Parameters = component.common.model.Struct.EPortal.Database.EmailNotifications.Parameters;
using EmailNotifications_SP = component.common.model.Struct.EPortal.Database.EmailNotifications.StoredProcedures;
using EmailTemplate_Column = component.common.model.Struct.EPortal.Database.EmailTemplates.Columns;
using EmailTemplate_Parameter = component.common.model.Struct.EPortal.Database.EmailTemplates.Parameters;
using EmailTemplate_SP = component.common.model.Struct.EPortal.Database.EmailTemplates.StoredProcedures;

namespace access.mytraining.Data
{
    public class EmailNotificationData : DatabaseHelper, IEmailNotificationData
    {
        private readonly IOracleRepository _oracleRepository;
        public EmailNotificationData(IOracleRepository oracleRepository)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
        }
        public async Task<EmailTemplateModel> GetEmailTemplateByName(string templateName)
        {
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = EmailTemplate_Column.TEMPLATENAME, Value = templateName } ,
                new OracleParameter() { ParameterName = EmailTemplate_Parameter.TEMPLATE_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
            };

            DataTable dtEmailTemplate = await Task.FromResult(_oracleRepository.GetDataTable(EmailTemplate_SP.SP_GET_EMAILTEMPLATE_BY_NAME, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtEmailTemplate != null && dtEmailTemplate.Rows.Count > 0)
            {
                return GetEmailTemplateFromDataRow(dtEmailTemplate.Rows[0]);
            }
            return null;
        }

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

        #region Helpers
        private EmailTemplateModel GetEmailTemplateFromDataRow(DataRow drEmailTemplate)
        {
            if (drEmailTemplate == null)
                return null;

            return new EmailTemplateModel()
            {
                Id = Convert.ToInt32(drEmailTemplate[EmailTemplate_Column.ID]),
                Subject = Convert.ToString(drEmailTemplate[EmailTemplate_Column.SUBJECT]),
                Message = Convert.ToString(drEmailTemplate[EmailTemplate_Column.MESSAGE]),
                ApplicationType = Convert.ToInt32(drEmailTemplate[EmailTemplate_Column.APPLICATIONTYPE]),
                ReplaceTags = Convert.ToString(drEmailTemplate[EmailTemplate_Column.REPLACETAGS]),
                TemplateName = Convert.ToString(drEmailTemplate[EmailTemplate_Column.TEMPLATENAME])
            };
        }
        #endregion
    }
}
