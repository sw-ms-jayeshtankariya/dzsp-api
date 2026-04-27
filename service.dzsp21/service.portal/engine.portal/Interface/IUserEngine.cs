using component.common.model;

using model.portal;
using System;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace engine.portal.Interface
{
    public interface IUserEngine
    {
        Task<AddUserResponseModel> AddAsync(AddUserRequsetModel model);
        Task<UpdateUserResponseModel> UpdateAsync(UpdateUserRequestModel model);
        Task<bool> DeleteAsync(string employeeId);
        Task<ViewUserModel> GetAsync(string employeeId);
        Task<GetUserResponseModel> GetAllAsync(GetUserRequestModel model);
        Task<AuthenticationResult> LoginAsync(X509Certificate2 certificate);
        Task<PKICertificateInfo> GetPKICertificateInfoAsync(X509Certificate2 certificate);
        Task<AuthenticationResult> LoginAsync(LoginModel model);
        Task<AuthenticationResult> RefreshTokenAsync(RefreshTokenModel model);
        Task<UserRegistrationResponseModel> VerifyRegistration(UserRegistrationRequestModel model);
        Task<ViewUserModel> GetUserProfileAsync();
        Task<UpdateUserProfileResponseModel> UpdateUserProfileAsync(UpdateUserProfileRequestModel model);
        Task<ChangePasswordResponseModel> ChangePasswordAsync(ChangePasswordRequestModel model);
        Task<GetUserFilterResponseModel> GetFilterAsync();
        Task<int> EnableLockedUserAccount(int unlocktime, int status, int resetDay);
        Task<bool> DisableUserAccountNotification(int activedays, int inactivedays, int status);
        Task<ForgotPasswordResponseModel> ResetPasswordAsync(ForgotPasswordRequestModel model);
        Task<ForgotPasswordResponseModel> VerifyUser(string employeeId);
        Task<bool> TrainingScheduleStatusUpdateNotification(DateTime startDate, DateTime endDate);
        Task<bool> LogoutAsync(LogoutModel model);
        Task<UserSettingModel> GetUserSettingByKey(GetUserSettingRequest request);
        Task<bool> TerminateUserAccount();
        Task<bool> RemovePkiCertificate();
        Task<bool> UpdatePkiCertificate(UpdatePKIRequestModel model);
        Task<bool> VerifyThumbprint(UserRegistrationRequestModel request);
    }
}
