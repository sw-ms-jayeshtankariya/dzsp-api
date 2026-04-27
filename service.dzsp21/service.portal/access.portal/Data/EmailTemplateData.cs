using access.portal.Interface;

using component.common.model.Struct;
using component.helper;
using component.repository;

using model.portal;

using Oracle.ManagedDataAccess.Client;

using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

using EmailTemplate_Column = component.common.model.Struct.EPortal.Database.EmailTemplates.Columns;
using EmailTemplate_Parameter = component.common.model.Struct.EPortal.Database.EmailTemplates.Parameters;
using EmailTemplate_SP = component.common.model.Struct.EPortal.Database.EmailTemplates.StoredProcedures;

namespace access.portal.Data
{
    public class EmailTemplateData : DatabaseHelper, IEmailTemplateData
    {
        private readonly IOracleRepository _oracleRepository;
        public EmailTemplateData(IOracleRepository oracleRepository)
        {
            _oracleRepository = oracleRepository;
            _oracleRepository.CreateConnection(DatabaseProvider.E_PORTAL_CONNECTION);
        }
        public async Task<ViewEmailTemplateModel> GetEmailTemplateByName(string templateName)
        {
            var parameters = new List<OracleParameter> {
                new OracleParameter() { ParameterName = EmailTemplate_Column.TEMPLATENAME, Value = templateName } ,
                new OracleParameter() { ParameterName = EmailTemplate_Parameter.TEMPLATE_REF_CURSOR, OracleDbType = OracleDbType.RefCursor , Direction = ParameterDirection.Output }
            };

            DataTable dtEmailTemplate = await Task.FromResult(_oracleRepository.GetDataTable(EmailTemplate_SP.SP_GET_EMAILTEMPLATE_BY_NAME, CommandType.StoredProcedure, parameters.ToArray()));
            if (dtEmailTemplate != null && dtEmailTemplate.Rows.Count > 0)
            {
                ViewEmailTemplateModel emailTemplate = GetEmailTemplateFromDataRow(dtEmailTemplate.Rows[0]);
                if (emailTemplate != null)
                    return emailTemplate;
            }
            return null;
        }

        #region Helpers
        private ViewEmailTemplateModel GetEmailTemplateFromDataRow(DataRow drEmailTemplate)
        {
            if (drEmailTemplate == null)
                return null;

            return new ViewEmailTemplateModel()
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
