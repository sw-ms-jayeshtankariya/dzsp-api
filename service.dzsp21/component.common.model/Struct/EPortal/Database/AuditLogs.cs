namespace component.common.model.Struct.EPortal.Database
{
    public struct AuditLogs
    {
        public class Parameters
        {
            public const string APP_ID = "appid";
            public const string EMPL_NAME = "employeename";
            public const string MODULE_ID = "moduleid";
            public const string ACTION = "logaction";
            public const string LOG_DATE = "logdate";
            public const string AUDITLOG_REF_CURSOR = "cvAuditLog";
            public const string SEARCH_KEY = "searchkey";
            public const string SORT_COLUMN = "sortcolumn";
            public const string SORT_DIRECTION = "sortdirection";
            public const string PAGE_INDEX = "pageindex";
            public const string PAGE_SIZE = "pagesize";
            public const string EMPLOYEE_NAMES = "emplNames";
            public const string APPLICATION_IDS = "appIds";
            public const string MODULE_IDS = "moduleIds";
            public const string START_DATE = "startdate";
            public const string END_DATE = "enddate";
            public const string TOTAL_RECORD = "totalrecord";
            public const string AUDITLOGFILTER_REF_CURSOR = "cvAuditLogFilter";
        }
        public class Columns
        {
            public const string ID = "ID";
            public const string EMPL_NAME = "EMPL_NAME";
            public const string APP_ID = "APP_ID";
            public const string MODULE_ID = "MODULE_ID";
            public const string ACTION = "ACTION";
            public const string LOG_DATE = "LOG_DATE";
            public const string APP_NAME = "APP_NAME";
            public const string MODULE_NAME = "MODULE_NAME";
        }
        public class Field
        {
            public const string EMPL_NAME = "EmployeeName";
            public const string APP_NAME = "AppName";
            public const string MODULE_NAME = "ModuleName";
            public const string SYSTEM = "System";
            public const string LOG_DATE = "LogDate";
        }
        public struct StoredProcedures
        {
            public const string GET_AUDIT_LOGS = "EPORTAL.AUDIT_LOGS_UTILITIES.GET_AUDIT_LOGS";
            public const string GET_AUDIT_LOG_FILTER = "EPORTAL.AUDIT_LOGS_UTILITIES.GET_AUDIT_LOG_FILTER";
            public const string INSERT_AUDIT_LOGS = "EPORTAL.AUDIT_LOGS_UTILITIES.INSERT_AUDITLOGS";
        }
        public struct User_Action
        {
            public const string REGISTER = "{0} has successfully registered in the {1} system.";
            public const string RE_REGISTER = "An Employee {0} with {1} and email address {2} successfully re-registered in the {3} system.";
            public const string FAILED_REGISTER = "An Employee with {0} and email address {1} attempted to register in the system but was unsuccessful.";
            public const string MAX_FAILED_REGISTER = "{0} was locked due to consecutive unsuccessful registration attempts.";
            public const string LOGIN = "{0} successfully logged into the {1} system.";
            public const string MAX_LOGIN_ATTEMPT = "The user account of {0} was locked due to consecutive unsuccessful login attempts.";
            public const string FAILED_LOGIN = "{0} attempted to log in but was unsuccessful.";
            public const string USER_NOT_FOUND = "{0} attempted to log in but does not exist.";
            public const string UPDATE_PROFILE = "The details are successfully updated for the user account details of {0}.";
            public const string PASSWORD_RESET = "{0}  initiated a password reset request.";
            public const string PASSWORD_CHANGE = "{0} successfully updated their password.";
            public const string LOGOUT = "{0} successfully logged out from the system.";

            public const string USER_ROLE_ASSIGN = "{0} assigned the {1} role for the {2} app to {3} user's account.";
            public const string USER_ROLE_REVOKE = "{0} revoked the {1} role for the {2} app from {3} user's account.";
            public const string USER_ROLE_AUTO_ASSIGN = "The {0} role has been automatically assigned to user {1} based on role effective date.";
            public const string USER_ROLE_AUTO_REVOKE = "The {0} role has been automatically revoked from user {1} based on role termination date.";
            public const string PKI_REGISTER = "{0} has successfully registered PKI Certificate in the {1} system.";
            public const string UPDATE_PKI_REGISTER = "{0} has successfully replace PKI Certificate in the {1} system.";
            public const string REMOVE_PKI_REGISTER = "{0} has successfully removed PKI Certificate from the {1} system.";
        }
        public struct Role_Action
        {
            public const string ROLE_CREATION = "{0} added a new role named {1} for the {2} app."; //"{0} had created {1} Role.";
            public const string ROLE_UPDATE = "{0} updated the {1} role of the {2} app.";
            public const string ROLE_DELETE = "{0} deleted the {1} role of the {2} app.";
            public const string ROLE_INACTIVE = "{0} inactivated the {1} role of the {2} app.";
        }

        public struct ProviderActions
        {
            public const string CREATE = "{0} created a new provider named {1}.";
            public const string UPDATE = "{0} updated the provider {1}.";
            public const string DELETE = "{0} deleted the provider {1}.";
            public const string CREATE_EMPLOYEE = "{0} added {1} to the {2} provider.";
            public const string DELETE_EMPLOYEE = "{0} deleted {1} from the {2} provider.";
            public const string DELETE_EMPLOYEES = "{0} deleted all employees from the {1} provider.";
        }
        public struct CourseActions
        {
            public const string CREATE = "{0} created a new course named {1}.";
            public const string UPDATE = "{0} updated the course {1}.";
            public const string ADD_MATERIAL_FILE = "{0} added the material for course {1}.";
            public const string ADD_MATERIAL_LINK = "{0} added the material for course {1}.";
            public const string DELETE_MATERIAL_FILE = "{0} deleted the material from course {1}.";
            public const string DELETE_MATERIAL_LINK = "{0} deleted the material from course {1}.";
            public const string DOWNLOAD_MATERIAL_FILE = "{0} downloaded the material of course {1}.";
            public const string DOWNLOAD_ACKNOWLEDGEMENT_FILE = "{0} downloaded the acknowledgement form of course {1}.";
        }
        public struct ScheduleActions
        {
            public const string CREATE = "{0} scheduled a training of the {1} for the date of {2}.";
            public const string UPDATE = "{0} updated the training scheduled of the {1} for the date of {2}.";
            public const string DELETE = "{0} deleted the training scheduled of the {1} for the date of {2}.";
            public const string GENERATE_CERTIFICATE_START = "{0} initiate the certificate generation for the training scheduled on {1} of course {2}.";
            public const string GENERATE_CERTIFICATE_END = "{0} completed the process of certificate generation for the training scheduled on {1} of course {2}.";
            public const string DOWNLOAD_ROSTER_COPY = "{0} downloaded a roster copy of the training scheduled on {1} of course {2}.";
        }
        public struct RosterActions
        {
            public const string ADDED = "{0} added the {1} into the rosters list of the training scheduled on {2} of course {3}.";
            public const string REMOVED = "{0} removed the {1} from the rosters list of the training scheduled on {2} of course {3}.";
            public const string SIGNEDUP = "{0} signed up for the training scheduled on {1} of course {2}.";
            public const string ATTENDED = "{0} marked the {1} as Attended for the training scheduled on {2} of course {3}.";
            public const string MISSED = "{0} marked the {1} as Missed for the training scheduled on {2} of course {3}.";
            public const string UPLOAD_CERTIFICATE_SUCCESS = "{0} uploaded a certificate/license for the {1} of the training scheduled on {2} of course {3}.";
            public const string UPLOAD_CERTIFICATE_ERROR = "An error occurred while uploading certificate for the {0} of the training scheduled on {1} of course {2}.";
            public const string DOWNLOAD_CERTIFICATE = "{0} downloaded a certificate/license for the {1} of the training scheduled on {2} of course {3}.";
            public const string DELETE_CERTIFICATE = "{0} deleted a certificate/license for the {1} of the training scheduled on {2} of course {3}.";
            public const string EXPORT = "{0} exported the roster list of the training scheduled on {1} of course {2}.";
            public const string SYSTEM_GENERATE_CERTIFICATE_SUCCESS = "The certificate generated successfully for the {0} of the training scheduled on {1} of course {2}.";
            public const string SYSTEM_GENERATE_CERTIFICATE_ERROR = "An error occurred while generating certificate for the {0} of the training scheduled on {1} of course {2}.";
        }
        public struct AuditLog_Action
        {
            public const string EXPORT = "{0} exported the Audit Log List";
        }

        public struct GroupApprover_Action
        {
            public const string GROUP_CREATION = "{0} added a new group named {1}.";
            public const string GROUP_UPDATE = "{0} updated the {1} group.";
            public const string GROUP_DELETE = "{0} deleted the {1} group.";
        }

        public struct PLC_Action
        {
            public const string ADD_JOB_DESCRIPTION_FILE = "{0} added the job description for plc {1}.";
            public const string DELETE_JOB_DESCRIPTION_FILE = "{0} deleted the job description from plc {1}.";
            public const string DOWNLOAD_JOB_DESCRIPTION_FILE = "{0} downloaded the job description of plc {1}.";

            public const string ASSOCIATE_COURSE = "{0} associated the course {1} for plc {2}.";
            public const string DISASSOCIATE_COURSE = "{0} disassociated the course {1} from plc {2}.";
        }
        public struct FormEngine_Action
        {
            public const string FORM_ENGINE_UPDATE = "{0} updated the {1} of the {2} app.";
            public const string FORM_ENGINE_GROUP_APPROVER_ADD = "{0} added {1} group(s) as group of approvers for {2} app.";
        }

        public struct EmployeeRecord_Action
        {
            public const string ADDED = "{0} added the employee record for the {1} of the course {2} completion on {3}.";
            public const string UPDATED = "{0} updated the employee record for the {1} of the course {2} completion on {3}.";
            public const string CURRENT_DELETE = "{0} deleted the employee record for the {1} of the course {2} completion on {3}.";

            public const string ARCHIVED_DELETE = "{0} deleted the employee archived record for the {1} of the course {2} completion on {3}.";
            //public const string ARCHIVED_ADD = "{0} added the archived training record {1} of the {2}.";
            //public const string ARCHIVED_UPDATE = "{0} updated the archived training record {1} of the {2}.";

            public const string DOWNLOAD_CURRENT_RECORD_FILE = "{0} downloaded a certificate/license for the {1} of the current training record {2}.";
            public const string DOWNLOAD_ARCHIVED_RECORD_FILE = "{0} downloaded a certificate/license for the {1} of the archived training record {2}.";
        }
    }
}
