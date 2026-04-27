using access.mytraining.Interface;
using AutoMapper;
using component.common.model;
using component.common.model.Struct;
using component.exception;
using component.helper;
using component.sessiontoken;
using db.mytraining.Entity;
using engine.mytraining.Interface;
using Microsoft.VisualBasic;
using model.mytraining;
using System;
using System.Threading.Tasks;
using static component.helper.EnumHelper;
using AuditLog_Fields = component.common.model.Struct.EPortal.Database.AuditLogs.Field;
using Provider_Actions = component.common.model.Struct.EPortal.Database.AuditLogs.ProviderActions;
using Providers_Fields = component.common.model.Struct.MyTraining.Database.Providers.Fields;

namespace engine.portal
{
    public class ProviderEngine : ValidationHelper, IProviderEngine
    {
        #region Properties
        private readonly IProviderData _providerData;
        private readonly IAuditLogData _auditLogData;
        private readonly ISessionTokenHandler _sessionTokenHandler;
        private readonly IMapper _mapper;
        #endregion

        #region Provider
        public ProviderEngine(IProviderData providerData, IAuditLogData auditLogData, ISessionTokenHandler sessionTokenHandler, IMapper mapper)
        {
            _providerData = providerData;
            _auditLogData = auditLogData;
            _sessionTokenHandler = sessionTokenHandler;
            _mapper = mapper;
        }
        public async Task<ViewProviderModel> GetAsync(string providerId)
        {
            _validateRequiredField(Providers_Fields.ID, providerId);

            var provider = await _providerData.GetByIdAsync(providerId);
            if (provider == null)
                throw new BadRequestCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.ID);

            return _mapper.Map<ViewProviderModel>(provider);
        }
        public async Task<AddUpdateProviderResponseModel> AddAsync(AddUpdateProviderRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateModel(model);

            var provider = await _providerData.GetByCodeAsync(model.Code);
            if (provider != null)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Providers_Fields.CODE);

            provider = _mapper.Map<Provider>(model);
            provider.LastModifiedBy = _sessionTokenHandler.SessionToken.EmployeeId;
            provider.LastModifiedOn = DateAndTime.Now;

            var success = false;
            var count = await _providerData.AddAsync(provider);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.CREATE, _sessionTokenHandler.SessionToken.FirstName, provider.Name)));
                if (model.CreateDefaultEmployee)
                {
                    provider = await _providerData.GetByCodeAsync(provider.Code);
                    if (provider != null)
                    {
                        count = await _providerData.AddEmployeeAsync(new AddProviderEmployeeRequestModel() { ProviderId = provider.Id, EmployeeId = provider.ContactId }, provider.LastModifiedBy);
                        if (count > 0)
                        {
                            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.CREATE_EMPLOYEE, AuditLog_Fields.SYSTEM, provider.Contact, provider.Name), AuditLog_Fields.SYSTEM));
                        }
                    }
                }
            }
            return new AddUpdateProviderResponseModel()
            {
                Success = success
            };
        }
        public async Task<AddUpdateProviderResponseModel> UpdateAsync(AddUpdateProviderRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Providers_Fields.ID, model.Id);

            _validateModel(model);

            var provider = await _providerData.GetByCodeAsync(model.Code);
            if (provider != null && model.Id != provider.Id)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Providers_Fields.CODE);

            if (provider == null)
                provider = await _providerData.GetByIdAsync(model.Id);

            if (provider == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.ID);

            provider = _mapper.Map<Provider>(model);
            provider.LastModifiedBy = _sessionTokenHandler.SessionToken.EmployeeId;
            provider.LastModifiedOn = DateAndTime.Now;

            var success = false;
            var count = await _providerData.UpdateAsync(provider);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.UPDATE, _sessionTokenHandler.SessionToken.FirstName, provider.Name)));
                if (model.CreateDefaultEmployee)
                {
                    var providerEmployee = await _providerData.GetEmployeeAsync(provider.Id, provider.ContactId);
                    if (providerEmployee == null)
                    {
                        count = await _providerData.AddEmployeeAsync(new AddProviderEmployeeRequestModel() { ProviderId = provider.Id, EmployeeId = provider.ContactId }, provider.LastModifiedBy);
                        if (count > 0)
                        {
                            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.CREATE_EMPLOYEE, AuditLog_Fields.SYSTEM, provider.Contact, provider.Name), AuditLog_Fields.SYSTEM));
                        }
                    }
                }
                else if (model.DeleteProviderEmployees)
                {
                    count = await _providerData.GetEmployeeCountAsync(provider.Id);
                    if (count > 0)
                    {
                        count = await _providerData.DeleteEmployeeAsync(provider.Id, string.Empty);
                        if (count > 0)
                        {
                            await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.DELETE_EMPLOYEES, AuditLog_Fields.SYSTEM, provider.Name), AuditLog_Fields.SYSTEM));
                        }
                    }
                }
            }
            return new AddUpdateProviderResponseModel()
            {
                Success = success
            };
        }

        public async Task<bool> DeleteAsync(string providerId)
        {
            _validateRequiredField(Providers_Fields.ID, providerId);

            var provider = await _providerData.GetByIdAsync(providerId);
            if (provider == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.ID);

            int count = await _providerData.GetCourseCountAsync(providerId);
            if (count > 0)
                throw new BadRequestCustomException(CommonException.REFERENCE_EXIST, Providers_Fields.COURCES);

            count = await _providerData.GetEmployeeCountAsync(providerId);
            if (count > 0)
            {
                await _providerData.DeleteEmployeeAsync(providerId, string.Empty);
            }

            var success = false;
            count = await _providerData.DeleteAsync(providerId);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.DELETE, _sessionTokenHandler.SessionToken.FirstName, provider.Name)));
            }
            return success;
        }

        public async Task<GetProviderResponseModel> GetAllAsync(GetProviderRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            return await _providerData.GetAllProvidersAsync(model);
        }
        public async Task<GetProviderFilterResponseModel> GetFilterAsync()
        {
            return await _providerData.GetFilterAsync();
        }
        #endregion

        #region Employees
        public async Task<GetProviderEmployeeResponseModel> GetAllEmployeeAsync(GetProviderEmployeeRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Providers_Fields.PROVIDER_ID, model.ParentId);

            return await _providerData.GetAllEmployeeAsync(model);
        }
        public async Task<AddProviderEmployeeResponseModel> AddEmployeeAsync(AddProviderEmployeeRequestModel model)
        {
            if (model == null)
                throw new BadRequestCustomException(CommonException.INVALID_DATA, CommonException.INVALID_DATA);

            _validateRequiredField(Providers_Fields.PROVIDER_ID, model.ProviderId);
            _validateRequiredField(Providers_Fields.EMPLOYEE_ID, model.EmployeeId);

            var provider = await _providerData.GetByIdAsync(model.ProviderId);
            if (provider == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.PROVIDER_ID);

            var providerEmployee = await _providerData.GetEmployeeAsync(model.ProviderId, model.EmployeeId);
            if (providerEmployee != null)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Providers_Fields.EMPLOYEE_ID);

            providerEmployee = await _providerData.GetEmployeeAsync(string.Empty, model.EmployeeId);
            if (providerEmployee == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.EMPLOYEE_ID);

            var createdBy = _sessionTokenHandler.SessionToken.EmployeeId;

            var success = false;
            var count = await _providerData.AddEmployeeAsync(model, createdBy);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.CREATE_EMPLOYEE, _sessionTokenHandler.SessionToken.FirstName, $"{providerEmployee.FirstName} {providerEmployee.LastName}", provider.Name)));
            }
            return new AddProviderEmployeeResponseModel()
            {
                Success = success
            };
        }
        public async Task<ViewProviderEmployeeModel> GetEmployeeAsync(string providerId, string employeeId)
        {
            _validateRequiredField(Providers_Fields.PROVIDER_ID, providerId);
            _validateRequiredField(Providers_Fields.EMPLOYEE_ID, employeeId);

            var providerEmployee = await _providerData.GetEmployeeAsync(providerId, employeeId);
            if (providerEmployee != null)
                throw new BadRequestCustomException(CommonException.ALREADY_EXIST, Providers_Fields.EMPLOYEE_ID);

            providerEmployee = await _providerData.GetEmployeeAsync(string.Empty, employeeId);
            if (providerEmployee == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.EMPLOYEE_ID);

            return _mapper.Map<ViewProviderEmployeeModel>(providerEmployee);
        }
        public async Task<bool> DeleteEmployeeAsync(string providerEmployeeId)
        {
            _validateRequiredField(Providers_Fields.PROVIDER_EMPLOYEE_ID, providerEmployeeId);

            if (!providerEmployeeId.Contains("_"))
                throw new NotFoundCustomException(CommonException.INVALID_DATA, Providers_Fields.PROVIDER_EMPLOYEE_ID);

            var providerId = providerEmployeeId.Split('_')[0];
            var employeeId = providerEmployeeId.Split('_')[1];

            var provider = await _providerData.GetByIdAsync(providerId);
            if (provider == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.PROVIDER_ID);

            var providerEmployee = await _providerData.GetEmployeeAsync(providerId, employeeId);
            if (providerEmployee == null)
                throw new NotFoundCustomException(CommonException.NO_RECORD_FOUND, Providers_Fields.ID);

            var success = false;
            var count = await _providerData.DeleteEmployeeAsync(providerId, employeeId);
            if (count > 0)
            {
                success = true;
                await _auditLogData.AddAsync(GetAuditLogRequestModel(string.Format(Provider_Actions.DELETE_EMPLOYEE, _sessionTokenHandler.SessionToken.FirstName, $"{providerEmployee.FirstName} {providerEmployee.LastName}", provider.Name)));
            }

            return success;
        }
        #endregion

        #region Helpers
        public void _validateModel(AddUpdateProviderRequestModel model)
        {
            _validateRequiredField(Providers_Fields.CODE, model.Code);
            _validateRequiredField(Providers_Fields.NAME, model.Name);
            _validateRequiredField(Providers_Fields.TYPE, model.Type);
            _validateRequiredField(Providers_Fields.CONTACT, model.Contact);
            //_validatePhoneNumber(Providers_Fields.PHONE, model.Phone);
            _validateEmail(Providers_Fields.EMAIL, model.Email);
            //_validateRequiredField(Providers_Fields.NOTES, model.Notes);
        }

        private AddAuditLogModel GetAuditLogRequestModel(string message, string emplName = "")
        {
            return new AddAuditLogModel()
            {
                EmplName = string.IsNullOrEmpty(emplName) ? (_sessionTokenHandler?.SessionToken?.FirstName ?? "-") : emplName,
                AppId = Convert.ToInt32(ApplicationEnum.MyTraining),
                ModuleId = Convert.ToInt32(ModuleEnum.ProviderManagement),
                Activity = message
            };
        }
        #endregion
    }
}
