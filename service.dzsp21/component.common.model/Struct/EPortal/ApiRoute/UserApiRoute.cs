namespace component.common.model.Struct.EPortal.ApiRoute
{
    public struct UserApiRoute
    {
        public struct Name
        {
            public const string Add = "user.add";
            public const string Edit = "user.edit";
            public const string Update = "user.update";
            public const string Profile = "user.getprofile";
            //public const string Profile = "user.editprofile";
            public const string ChangePassword = "user.changepassword";
            public const string Filter = "user.filter";
            public const string Delete = "user.delete";
            public const string List = "user.list";
            public const string Login = "user.login";
            public const string RefreshToken = "user.refreshtoken";
            public const string VerifyRegistration = "user.verifyregistration";
            public const string ResetPassword = "user.resetpassword";
            public const string VerifyUser = "user.verifyuser";
            public const string Logout = "user.logout";
            public const string Authenticate = "user.authenticate";
            public const string Setting = "user.setting";
            public const string Upload = "user.upload";
            public const string RemovePkiCertificate = "user.removepkicertificate";
            public const string UpdatePkiCertificate = "user.updatepkicertificate";
            public const string GetPKICertificateInfo = "user.getpkicertificateinfo";
            public const string VerifyThumbprint = "user.verifthumbprint";
        }
        public struct Route
        {
            public const string Global = "api/user";
            public const string List = "list";
            public const string Add = "";
            public const string Edit = "{id}";
            public const string Update = "";
            public const string Profile = "profile";
            public const string Filter = "filter";
            //public const string EditProfile = "updateprofile";
            public const string ChangePassword = "changepassword";
            public const string Delete = "";
            public const string Login = "login";
            public const string RefreshToken = "refreshtoken";
            public const string VerifyRegistration = "verifyregistration";
            public const string VerifyUser = "verifyuser/{id}";
            public const string ResetPassword = "resetpassword";
            public const string Logout = "logout";
            public const string Authenticate = "authenticate";
            public const string Setting = "setting";
            public const string Upload = "upload";
            public const string RemovePkiCertificate = "removepkicertificate";
            public const string UpdatePkiCertificate = "updatepkicertificate";
            public const string GetPKICertificateInfo = "getpkicertificateinfo";
            public const string VerifyThumbprint = "verifthumbprint";
        }
        public struct Error
        {
            public const string MAX_ATTEMPT = "MaxAttemptRegistration";
            public const string MAX_LOGIN_ATTEMPT = "MaxLoginAttempt";
            public const string ACCOUNT_LOCKED = "AccountLocked";
            public const string ACCOUNT_INACTIVE = "AccountInActive";
            public const string INVALID_CREDENTIAL = "InvalidCredential";
            public const string CAN_NOT_USE_LAST_24_PASSWORD = "CanNotUseLast24Password";
            public const string CAN_NOT_USE_DUPLICATE_PKI_CERTIFICATE = "CanNotUseDuplicateCertificate";
            public const string INVALID_ASSIGN_DATE = "InvalidAssignDate";
            public const string INVALID_EXPIRY_DATE = "InvalidExpiryDate";
        }
    }
}
