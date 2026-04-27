using access.portal.Interface;
using component.common.model;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;
using engine.portal.Interface;
using model.portal;
using System;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using AuditLog_Action = component.common.model.Struct.EPortal.Database.AuditLogs.AuditLog_Action;

namespace engine.portal
{
    public class AuditLogEngine : ValidationHelper, IAuditLogEngine
    {
        #region Properties
        private readonly IAuditLogData _auditlogData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        public string EmployeeName = string.Empty;
        #endregion

        public AuditLogEngine(IAuditLogData auditlogData, ISessionTokenHandler sessionTokenHandler)
        {
            _auditlogData = auditlogData;
            _sessionTokenHandler = sessionTokenHandler;
            EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
        }

        public async Task<GetAuditLogFilterResponseModel> GetFilterAsync()
        {
            return await _auditlogData.GetFilterAsync();
        }
        public async Task<GetAuditLogResponseModel> GetAllAsync(GetAuditLogRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);
            var result = await _auditlogData.GetAllAsync(model);
            if (result != null && result.TotalRecords > 0)
            {
                if (model.Export)
                {
                    await _auditlogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.EXPORT, EmployeeName)));
                }
                return result;
            }
            return result;
        }
        private AddAuditLogModel GetAuditLog(string Message)
        {
            return new AddAuditLogModel()
            {
                EmplName = EmployeeName,
                AppId = Convert.ToInt32(ApplicationEnum.Eportal),
                ModuleId = Convert.ToInt32(ModuleEnum.AuditLogs),
                Activity = Message
            };
        }
    }
}
