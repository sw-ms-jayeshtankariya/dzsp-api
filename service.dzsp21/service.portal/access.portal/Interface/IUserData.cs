using component.common.model;
using component.common.model.EPortal.Entity;
using db.portal.Entity;

using model.portal;

using System;

using System.Collections.Generic;
using System.Threading.Tasks;

namespace access.portal.Interface
{
    public interface IUserData
    {
        Task<int> AddAsync(User user);
        Task<int> UpdateAsync(User user, string userId, List<EmployeeRoleRequestModel> employeeRoles = null);
        Task<int> UpdateProfileAsync(User user);
        Task<int> UpdateRegestrationAsync(User user);
        Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model);
        Task<User> GetByLogin(LoginModel model);
        Task<User> GetByThumbprint(string thumbprint);
        Task<User> GetByIdAsync(string employeeId);
        Task<UserRegistrationResponseModel> VerifyRegistration(UserRegistrationRequestModel model);
        Task<GetUserFilterResponseModel> GetFilterAsync();
        Task<PreRegistration> UpsertPreRegestrationAsync(string employeeId, DateTime failedattemptdt);
        Task<PreRegistration> GetPreRegistrationByIdAsync(string employeeId);
        Task<int> DeletePreRegestrationAsync(string employeeId);
        Task<int> EnableLockedUserAccount(int unlocktime, int status, int resetDay);
        Task<List<ViewUserModel>> DisableUserAccountNotification(int activedays, int inactivedays, int status);
        Task<int> UpdateEmployeePassword(User user);
        Task<List<ApplicationModel>> GetUserRoleApplicationModels(string employeeId);
        Task<List<ViewUserModel>> GetEmployeesByRoleId(int roleId);
        Task<List<TrainingScheduleNotification>> GetTrainingScheduleUpdateNotification(DateTime startDate, DateTime endDate);
        Task<UserSettingModel> GetUserSettingByKey(GetUserSettingRequest request);
        Task<List<AdminUsersModel>> GetAllAdminUsersByApplicationId(List<int> applicationIds);
        Task<List<string>> GetTerminatedUsers();
        Task<int> UpdatePKIAsync(User user, string userId);
        Task<int> CheckThumbprintAlreadyExits(string thumbprint, string employeeId);
        Task<User> UpdateLoginActivity(User user);
    }
}
