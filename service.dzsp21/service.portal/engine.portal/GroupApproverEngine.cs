using access.portal.Interface;

using AutoMapper;

using component.common.model;
using component.common.model.EPortal.Entity;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;

using engine.portal.Interface;

using model.portal;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using static component.helper.EnumHelper;

using AuditLog_Action = component.common.model.Struct.EPortal.Database.AuditLogs.GroupApprover_Action;
using GroupApprover_Field = component.common.model.Struct.EPortal.Database.GroupApprovers.Field;

namespace engine.portal
{
    public class GroupApproverEngine : ValidationHelper, IGroupApproverEngine
    {
        #region Properties
        private readonly IGroupApproverData _groupApproverData;
        private readonly IMapper _mapper;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly IAuditLogData _auditLogData;
        public string EmployeeName = string.Empty;
        public string EmployeeId = string.Empty;
        private readonly IFormEngineData _formEngineData;
        #endregion

        public GroupApproverEngine(IGroupApproverData groupApproverData, IFormEngineData formEngineData, IMapper mapper, ISessionTokenHandler sessionTokenHandler, IAuditLogData auditLogData)
        {
            _groupApproverData = groupApproverData;
            _mapper = mapper;
            _sessionTokenHandler = sessionTokenHandler;
            _auditLogData = auditLogData;
            _formEngineData = formEngineData;
            EmployeeId = _sessionTokenHandler?.SessionToken?.EmployeeId;
            EmployeeName = _sessionTokenHandler?.SessionToken?.FirstName;
        }
        /// <summary>
        /// Get All Groups
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<GetGroupApproverResponseModel> GetAllAsync(GetGroupApproverRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _groupApproverData.GetAllAsync(model);
        }
        /// <summary>
        /// Get Group by Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<ViewGroupApproverModel> GetAsync(string id)
        {
            (List<GroupApprover> group, List<GroupUsers> lstUsers) = await _groupApproverData.GetByIdAsync(new List<string> { id });
            if (group == null || !group.Any())
            {
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, GroupApprover_Field.GRP_KEY);
            }
            else
            {
                ViewGroupApproverModel groups = _mapper.Map<ViewGroupApproverModel>(group[0]);
                if (lstUsers != null && lstUsers.Any())
                {
                    groups.Approvers = lstUsers.Select(x => x.EmployeeId).Distinct().ToList();
                    groups.Departments = lstUsers.Select(x => x.DepartmentKey).Distinct().ToList();
                    groups.Annexes = lstUsers.Select(x => x.AnnexKey).Distinct().ToList();
                }
                return groups;
            }
        }
        /// <summary>
        /// Add Group
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<AddGroupApproverResponseModel> AddAsync(AddGroupApproverRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(GroupApprover_Field.GROUP_NAME, model.GroupName);
            _validateRequiredField(GroupApprover_Field.GROUP_TYPE, model.GroupType);

            if (model.Approvers == null || (model.Approvers != null && !model.Approvers.Any()))
                throw new BadRequestCustomException(CommonException.REQUIRED_FIELD, GroupApprover_Field.APPROVERS);

            GroupApprover group = await _groupApproverData.GetByNameAsync(model.GroupName);
            if (group != null)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, GroupApprover_Field.GROUP_NAME);

            group = _mapper.Map<GroupApprover>(model);
            group.CreatedBy = EmployeeId;
            group.Status = (int)AccountStatus.Active;

            string grpKey = await _groupApproverData.AddAsync(group);

            if (!string.IsNullOrEmpty(grpKey))
            {
                _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.GROUP_CREATION, EmployeeName, model.GroupName)));

                if (model.Approvers != null && model.Approvers.Any())
                    _ = _groupApproverData.AddGroupUsersAsync(grpKey, model.Approvers);
            }

            return new AddGroupApproverResponseModel()
            {
                Success = !string.IsNullOrEmpty(grpKey)
            };
        }
        /// <summary>
        /// Update Group
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        /// <exception cref="BadRequestCustomException"></exception>
        public async Task<UpdateGroupApproverResponseModel> UpdateAsync(UpdateGroupApproverRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(GroupApprover_Field.GRP_KEY, model.GroupKey);
            _validateRequiredField(GroupApprover_Field.GROUP_NAME, model.GroupName);
            _validateRequiredField(GroupApprover_Field.GROUP_TYPE, model.GroupType);

            if (model.Approvers == null || (model.Approvers != null && !model.Approvers.Any()))
                throw new BadRequestCustomException(CommonException.REQUIRED_FIELD, GroupApprover_Field.APPROVERS);

            GroupApprover group = await _groupApproverData.GetByNameAsync(model.GroupName);
            if (group != null && model.GroupKey != group.GroupKey)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, GroupApprover_Field.GROUP_NAME);

            (List<GroupApprover> groups, _) = await _groupApproverData.GetByIdAsync(new List<string> { model.GroupKey });
            if (groups == null || !groups.Any())
            {
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, GroupApprover_Field.GRP_KEY);
            }

            group = groups[0];

            group = _mapper.Map<GroupApprover>(model);
            group.ModifiedBy = EmployeeId;

            int count = await _groupApproverData.UpdateAsync(group);
            if (count > 0)
            {
                _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.GROUP_UPDATE, EmployeeName, model.GroupName)));
                if (model.Approvers != null && model.Approvers.Any())
                    await _groupApproverData.AddGroupUsersAsync(model.GroupKey, model.Approvers);
            }

            return new UpdateGroupApproverResponseModel()
            {
                Success = count > 0
            };
        }
        /// <summary>
        /// Delete Group
        /// </summary>
        /// <param name="grpKey"></param>
        /// <returns></returns>
        /// <exception cref="NotFoundCustomException"></exception>
        public async Task<UpdateGroupApproverResponseModel> DeleteAsync(string grpKey)
        {
            (List<GroupApprover> group, _) = await _groupApproverData.GetByIdAsync(new List<string> { grpKey });
            if (group == null || !group.Any())
            {
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, GroupApprover_Field.GRP_KEY);
            }

            List<ViewFormEngineModel> formDetail = await _formEngineData.GetFormDetailByGroupId(grpKey);
            if (formDetail != null && formDetail.Count > 0)
            {
                throw new NotFoundCustomException(CommonException.CANT_DELETE_ASSIGNED_GROUP, GroupApprover_Field.GRP_KEY);
            }

            var count = await _groupApproverData.DeleteAsync(grpKey, EmployeeId);
            if (count > 0)
            {
                _ = await _auditLogData.AddAsync(GetAuditLog(string.Format(AuditLog_Action.GROUP_DELETE, EmployeeName, group[0].GroupName)));
            }
            return new UpdateGroupApproverResponseModel()
            {
                Success = count > 0
            };
        }


        #region Helpers
        private AddAuditLogModel GetAuditLog(string Message)
        {
            return new AddAuditLogModel()
            {
                EmplName = EmployeeName,
                AppId = Convert.ToInt32(ApplicationEnum.Eportal),
                ModuleId = Convert.ToInt32(ModuleEnum.GroupsOfApprovers),
                Activity = Message
            };
        }

        #endregion
    }
}
