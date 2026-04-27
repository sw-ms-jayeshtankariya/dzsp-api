namespace component.common.model.Struct.EPortal.Database
{
    public struct EmailTemplates
    {
        public const string ACCOUNT_ACTIVATION = "Account_Activation";
        public const string PASSWORD_RESET_SUCCESSFUL = "Password_Reset_Successful";
        public const string PROFILE_UPDATE_SUCESSFUL = "Profile_Update_Sucessful";
        public const string CHANGE_PASSWORD_SUCCESSFUL = "Change_Password_Successful";
        public const string _173_DAYS_NO_LOGON = "173_Days_No_Logon";
        public const string _180_DAYS_NO_LOGON = "180_Days_No_Logon";
        public const string REQUIRED_TRAINING_EXPIRING = "Required_Training_expiring";
        public const string REQUIRED_TRAINING_EXPIRED = "Required_Training_expired";
        public const string REQUIRED_TRAINING_MISSING = "Required_Training_missing";
        public const string REQUIRED_CYBER_AWARENESS_CERT_EXPIRING_EXPIRED = "Required_Cyber_Awareness_Cert_expiring_expired";
        public const string REQUIRED_CYBER_AWARENESS_CERT_MISSING = "Required_Cyber_Awareness_Cert_missing";
        public const string EMPLOYEE_TRAINING_RECORD_UPDATED = "Employee_Training_Record_updated";
        public const string EMPLOYEE_TRAINING_RECORD_ADDED = "Employee_Training_Record_added";
        public const string ADDED_TRAINING_REQUIREMENT_TO_EMPLOYEE = "Added_Training_Requirement_to_employee";
        public const string ADD_EMPLOYEE_RECORD_TRAINING_RECORDS = "Add_Employee_record_Training_Records";
        public const string UPDATE_EMPLOYEE_RECORD_IN_TRAINING_RECORDS = "Update_Employee_record_in_Training_Records";
        public const string EMPLOYEE_COMPLETED_TRAINING = "Employee_completed_training";
        public const string UPCOMING_TRAININGS = "Upcoming_Trainings";
        public const string TRAINING_REMINDER = "Training_Reminder";
        public const string NON_DZSP_ATTENDEES_UPDATED_TO_ATTENDED = "Non_DZSP_Attendees_updated_to_attended";
        public const string DZSP_ATTENDEES_UPDATED_TO_ATTENDED = "DZSP_Attendees_updated_to_attended";
        public const string ADD_EMPLOYEE_TO_PROVIDER = "Add_Employee_to_provider";
        public const string ROLE_UPDATE_NOTIFICATION = "Role_Update_Notification";
        public const string TRAINING_SCHEDULE_STATUS_UPDATE_NOTIFICATION = "Training_Schedule_Status_Update_Notification";
        public const string ROLE_ASSIGN_NOTIFICATION = "Role_Assign_Notification";
        public const string ROLE_REVOKE_NOTIFICATION = "Role_Revoke_Notification";

        public const string TRAINING_SESSION_CANCELLATION = "Training_Session_Cancellation";
        public const string TRAINING_ROSTER_ADDED = "Training_Roster_Added";
        public const string TRAINING_ROSTER_MISSED = "Training_Roster_Missed";
        public const string TRAINING_ROSTER_ATTENDED = "Training_Roster_Attended";
        public const string TRAINING_ROSTER_REMOVED = "Training_Roster_Removed";
        public const string TRAINING_ROSTER_GENERATE_CERTIFICATE = "Training_Roster_Generate_Certificate";
        public const string TRAINING_ROSTER_UPLOAD_CERTIFICATE = "Training_Roster_Upload_Certificate";
        public const string TRAINING_ROSTER_UPLOAD_ACKNOWLEDGEMENT = "Training_Roster_Upload_Acknowledgement";
        public const string TRAINING_COMPLETION = "Training_Completion";
        public const string GENERATE_CERTIFICATE_PROCESS_END = "Generate_Certificate_Process_End";

        public const string ROLEREVOKE_ON_USERTERMINATION = "RoleRevoke_On_UserTermination";

        public const string FORM_APPROVAL_ASSIGNMENT = "Form_Approval_Assignment";

        public class Parameters
        {
            public const string TEMPLATE_REF_CURSOR = "cvTemplate";
        }
        public struct StoredProcedures
        {
            public const string SP_GET_EMAILTEMPLATE_BY_NAME = "EPORTAL.EMAILTEMPLATE_UTILITIES.GET_EMAILTEMPLATE_BY_NAME";
        }
        public class Columns
        {
            public const string ID = "ID";
            public const string TEMPLATENAME = "TEMPLATENAME";
            public const string SUBJECT = "SUBJECT";
            public const string MESSAGE = "MESSAGE";
            public const string APPLICATIONTYPE = "APPLICATIONTYPE";
            public const string REPLACETAGS = "REPLACETAGS";
        }
    }
}
