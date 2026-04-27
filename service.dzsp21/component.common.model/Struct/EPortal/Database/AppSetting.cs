namespace component.common.model.Struct.EPortal.Database
{
    public struct AppSetting
    {
        public class Parameters
        {
            public const string KEY_NAME = "APP_KEY";
            public const string KEY_VALUE = "APP_VALUE";
            public const string APP_SETTING_REF_CURSOR = "cvAppSetting";

        }
        public class Columns
        {
            public const string KEY_NAME = "APP_KEY";
            public const string KEY_VALUE = "APP_VALUE";

        }
        public class Fields
        {
            public const string KEY_NAME = "KeyName";
            public const string KEY_VALUE = "KeyValue";
        }

        public struct AppSettingKeys
        {
            public const string MAX_UPLOAD_CHUNK_BYTES = "MaxUploadChunkBytes";

            public const string USER_ACCOUNT_DEACTIVATE_REMINDER_DAYS = "UserAccountDeactivateReminderDays";
            public const string USER_ACCOUNT_DEACTIVATED_AFTER_DAYS = "UserAccountDeactivatedAfterDays";
            public const string MAX_UPLOAD_SIZE_BYTES = "MaxUploadSizeBytes";
            public const string VALID_FILE_TYPES = "ValidFileTypes";

            public const string MAX_LOGIN_ATTEMPT = "MaxLoginAttempt";
            public const string LOGIN_LOCK_PERIOD = "LoginLockPeriod";

            public const string MAX_REGISTRATION_FAILED_ATTEMPT = "MaxRegistrationFailedAttempt";
            public const string REGISTRATION_UNLOCKTIME = "RegistrationUnlockTime";
            public const string RESET_LOGIN_ACTIVE_DAY = "ResetLoginActiveDay";

            public const string EPORTAL_WEBSITE_ADDRESS = "EportalWebSiteAddress";
            public const string SYSTEM_CONTRACT_EMAILID = "SystemContractEmailId";
            public const string SERVICE_DESK_EMAILID = "ServiceDeskEmailId";
            public const string SERVICE_DESK_CONTACTNO = "ServiceDeskContactNo";

            public const string MAX_PASSWORD_HISTORY = "MaxPasswordHistory";
            public const string PASSWORD_EXPIRE_DAYS = "PasswordExpireDays";
            public const string PASSWORD_EXPIRE_REMINDER_DAYS = "PasswordExpireReminderDays";

            public const string ROSTER_LIST_URL = "RosterListUrl";
            public const string MATERIAL_FILE_PATH = "MaterialFilePath";

            public const string MAX_UPLOAD_SIZE_BYTES_FOR_JOB_FILE = "MaxUploadSizeBytesForJobFile";
            public const string VALID_FILE_TYPES_FOR_JOB_FILE = "ValidFileTypesForJobFile";

            public const string BASE_DIRECTORY_PATH = "BaseDirectoryPath";
            public const string TEMP_UPLOAD_FILE_PATH = "TempUploadFilePath";

            public const string ROSTER_FILE_PATH = "RosterFilePath";
            public const string COURSE_CERTIFICATE_FILE_PATH = "CourseCertificateFilePath";
            public const string LICENSE_CERTIFICATE_FILE_PATH = "LicenseCertificateFilePath";
            public const string JOB_DESCRIPTION_FILE_PATH = "JobDescriptionFilePath";
        }

        public struct StoredProcedures
        {
            public const string SP_GET_APP_SETTINGS = "eportal.APPLICATION_SETTING_UTILITIES.GET_APPLICATIONSETTINGS";
        }
    }
}
